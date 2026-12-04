using System.Net;
using System.Net.Http.Json;
using Common.DTOs;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace StoreOnline.Tests;

public sealed partial class CommercePostgresTests
{
    [PostgresFact]
    public async Task Guest_cart_import_preserves_remote_lines_uses_max_quantities_and_is_idempotent()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var device = await CustomerLogin(factory);
        using var staff = await Login(factory);
        await device.PutAsJsonAsync("/api/carritos/actual/productos/1", new
        {
            cantidad = 5
        });
        var import = new
        {
            detalles = new[] { new { productoID = 1, cantidad = 3 }, new { productoID = 2, cantidad = 2 } }
        };
        var responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => device.PostAsJsonAsync("/api/carritos/actual/importar", import)));
        foreach (var response in responses)
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        using var otherDevice = await CustomerLogin(factory);
        var cart = (await otherDevice.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!;
        Assert.Equal(2, cart.Detalles.Count);
        Assert.Equal(5, cart.Detalles.Single(d => d.ProductoID == 1).Cantidad);
        Assert.Equal(2, cart.Detalles.Single(d => d.ProductoID == 2).Cantidad);
        Assert.Equal(850m, cart.Total);
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.PostAsJsonAsync("/api/carritos/actual/importar", import)).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(1, await db.Carritos.CountAsync());
            (await db.Productos.SingleAsync(p => p.ProductoID == 2)).Activo = false;
            await db.SaveChangesAsync();
        }
        Assert.Equal(HttpStatusCode.Conflict, (await device.PostAsJsonAsync("/api/carritos/actual/importar", new
        {
            detalles = new[] { new { productoID = 1, cantidad = 8 } }
        })).StatusCode);
        cart = (await device.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!;
        Assert.Equal(5, cart.Detalles.Single(d => d.ProductoID == 1).Cantidad);
        Assert.Equal(HttpStatusCode.NoContent, (await device.DeleteAsync("/api/carritos/actual/productos/2")).StatusCode);
    }

    [PostgresFact]
    public async Task Checkout_from_persisted_cart_clears_once_and_retries_preserve_new_cart_contents()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await CustomerLogin(factory);
        using var staff = await Login(factory);
        await customer.PutAsJsonAsync("/api/carritos/actual/productos/1", new
        {
            cantidad = 2
        });
        var request = new PedidoDesdeCarritoDTO
        {
            SolicitudID = Guid.NewGuid(),
            SucursalID = 1,
            DetallesEsperados = [new() { ProductoID = 1, Cantidad = 3 }]
        };
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PostAsJsonAsync("/api/pedidos/desde-carrito", request)).StatusCode);
        request.DetallesEsperados[0].Cantidad = 2;
        var response = await customer.PostAsJsonAsync("/api/pedidos/desde-carrito", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var order = (await response.Content.ReadFromJsonAsync<PedidoGetDTO>())!;
        Assert.Equal(180m, order.TotalEstimado);
        Assert.Equal(2, Assert.Single(order.Detalles).Cantidad);
        Assert.Empty((await customer.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!.Detalles);
        await customer.PutAsJsonAsync("/api/carritos/actual/productos/2", new
        {
            cantidad = 3
        });
        response = await customer.PostAsJsonAsync("/api/pedidos/desde-carrito", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(order.PedidoID, (await response.Content.ReadFromJsonAsync<PedidoGetDTO>())!.PedidoID);
        var cart = (await customer.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!;
        Assert.Equal(2, Assert.Single(cart.Detalles).ProductoID);
        Assert.Equal(3, cart.Detalles[0].Cantidad);
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.PostAsJsonAsync("/api/pedidos/desde-carrito", request)).StatusCode);
        await using (var db = postgres.Context(connection))
            Assert.Equal(1, await db.Pedidos.CountAsync());
        Assert.Equal(10, await Stock(connection));
    }

    [PostgresFact]
    public async Task Checkout_failure_preserves_cart_and_rolls_back_order_then_same_key_can_retry()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await CustomerLogin(factory);
        await customer.PutAsJsonAsync("/api/carritos/actual/productos/1", new
        {
            cantidad = 2
        });
        await using (var db = postgres.Context(connection))
        {
            await db.Database.ExecuteSqlRawAsync("CREATE FUNCTION reject_cart_clear() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test failure'; END $$; CREATE TRIGGER reject_cart_clear BEFORE UPDATE ON carrito FOR EACH ROW EXECUTE FUNCTION reject_cart_clear();");
        }
        var request = new PedidoDesdeCarritoDTO { SolicitudID = Guid.NewGuid(), SucursalID = 1 };
        Assert.False((await customer.PostAsJsonAsync("/api/pedidos/desde-carrito", request)).IsSuccessStatusCode);
        Assert.Equal(2, Assert.Single((await customer.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!.Detalles).Cantidad);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(0, await db.Pedidos.CountAsync());
            await db.Database.ExecuteSqlRawAsync("DROP TRIGGER reject_cart_clear ON carrito;");
        }
        Assert.Equal(HttpStatusCode.OK, (await customer.PostAsJsonAsync("/api/pedidos/desde-carrito", request)).StatusCode);
        Assert.Empty((await customer.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!.Detalles);
    }

    [PostgresFact]
    public async Task Customer_can_resume_cart_and_quote_on_another_device_and_employee_issues_frozen_quote()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var first = await CustomerLogin(factory);
        using var second = await CustomerLogin(factory);
        using var staff = await Login(factory);
        await first.PutAsJsonAsync("/api/carritos/actual/productos/1", new
        {
            cantidad = 2
        });
        Assert.Equal(2, Assert.Single((await second.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!.Detalles).Cantidad);
        await second.PutAsJsonAsync("/api/carritos/actual/productos/1", new
        {
            cantidad = 3
        });
        Assert.Equal(3, Assert.Single((await first.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!.Detalles).Cantidad);
        var response = await first.PostAsJsonAsync("/api/cotizaciones/desde-carrito", new
        {
            sucursalID = 1
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var quote = (await response.Content.ReadFromJsonAsync<CotizacionGetDTO>())!;
        var resumed = (await second.GetFromJsonAsync<CotizacionGetDTO>($"/api/cotizaciones/{quote.CotizacionID}"))!;
        Assert.Equal(270m, resumed.TotalEstimado);
        Assert.Equal(HttpStatusCode.Forbidden, (await first.PatchAsJsonAsync($"/api/cotizaciones/{quote.CotizacionID}/estado", new
        {
            estado = "EMITIDA"
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await second.PutAsJsonAsync($"/api/cotizaciones/{quote.CotizacionID}", new
        {
            detalles = new[] { new { productoID = 1, cantidad = 4 } }
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await staff.PatchAsJsonAsync($"/api/cotizaciones/{quote.CotizacionID}/estado", new
        {
            estado = "EMITIDA"
        })).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            (await db.Productos.SingleAsync(p => p.ProductoID == 1)).PrecioUnitario = 500;
            await db.SaveChangesAsync();
        }
        Assert.Equal(HttpStatusCode.OK, (await first.PatchAsJsonAsync($"/api/cotizaciones/{quote.CotizacionID}/estado", new
        {
            estado = "ACEPTADA"
        })).StatusCode);
        resumed = (await second.GetFromJsonAsync<CotizacionGetDTO>($"/api/cotizaciones/{quote.CotizacionID}"))!;
        Assert.Equal("ACEPTADA", resumed.Estado);
        Assert.Equal(360m, resumed.TotalEstimado);
        Assert.Equal(3, Assert.Single((await first.GetFromJsonAsync<CarritoGetDTO>("/api/carritos/actual"))!.Detalles).Cantidad);
        Assert.Equal(10, await Stock(connection));
    }
}