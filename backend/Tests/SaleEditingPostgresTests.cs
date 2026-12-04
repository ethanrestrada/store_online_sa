using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Common.DTOs;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace StoreOnline.Tests;

public sealed partial class CommercePostgresTests
{
    [PostgresFact]
    public async Task Sale_edit_replaces_lines_persists_quantities_and_ignores_client_prices_and_identity()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var staff = await Login(factory);
        var id = await CreateSale(staff, connection);
        int lineId;
        await using (var db = postgres.Context(connection))
            lineId = await db.DetallesVenta.Select(d => d.DetalleVentaID).SingleAsync();
        var edit = new
        {
            estado = "PENDIENTE",
            usuarioID = 999,
            sucursalID = 3,
            total = 0.01m,
            serie = "FORGED",
            detalles = new[] {
                new { productoID = 1, cantidad = 3, precioUnitario = 0.01m },
                new { productoID = 2, cantidad = 2, precioUnitario = 0.01m }
            }
        };
        Assert.Equal(HttpStatusCode.OK, (await staff.PutAsJsonAsync($"/api/ventas/{id}", edit)).StatusCode);
        var saved = (await staff.GetFromJsonAsync<VentaGetDTO>($"/api/ventas/{id}"))!;
        Assert.Equal(id, saved.VentaID);
        Assert.Equal(1, saved.SucursalID);
        Assert.Equal(670m, saved.Total);
        Assert.Equal(2, saved.Usuario!.UsuarioID);
        Assert.StartsWith("VTA-", saved.Serie);
        Assert.Equal(3, saved.Detalles.Single(d => d.Producto.ProductoID == 1).Cantidad);
        Assert.Equal(lineId, saved.Detalles.Single(d => d.Producto.ProductoID == 1).DetalleVentaID);
        // Removing a line deactivates it; adding it later restores its identity rather than duplicating it.
        Assert.Equal(HttpStatusCode.OK, (await staff.PutAsJsonAsync($"/api/ventas/{id}", new
        {
            estado = "PENDIENTE",
            detalles = new[] { new { productoID = 2, cantidad = 1 } }
        })).StatusCode);
        var removed = (await staff.GetFromJsonAsync<VentaGetDTO>($"/api/ventas/{id}"))!;
        Assert.Single(removed.Detalles);
        Assert.Equal(200m, removed.Total);
        Assert.Equal(HttpStatusCode.OK, (await staff.PutAsJsonAsync($"/api/ventas/{id}", edit)).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(2, await db.DetallesVenta.CountAsync());
            Assert.Equal(3, (await db.DetallesVenta.SingleAsync(d => d.DetalleVentaID == lineId)).Cantidad);
        }
        Assert.Equal(10, await Stock(connection));
        Assert.Equal(5, await Stock(connection, product: 2));
    }

    [PostgresFact]
    public async Task Sale_edit_and_payment_are_atomic_and_replaying_payment_does_not_move_stock_twice()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var staff = await Login(factory);
        var id = await CreateSale(staff, connection);
        var edit = new
        {
            estado = "PAGADO",
            detalles = new[] { new { productoID = 1, cantidad = 3 }, new { productoID = 2, cantidad = 2 } }
        };
        var responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => staff.PutAsJsonAsync($"/api/ventas/{id}", edit)));
        foreach (var response in responses)
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        Assert.Equal(7, await Stock(connection));
        Assert.Equal(3, await Stock(connection, product: 2));
        var saved = (await staff.GetFromJsonAsync<VentaGetDTO>($"/api/ventas/{id}"))!;
        Assert.Equal("PAGADO", saved.Estado);
        Assert.Equal(670m, saved.Total);
        Assert.Equal(HttpStatusCode.Conflict, (await staff.PutAsJsonAsync($"/api/ventas/{id}", new
        {
            estado = "PAGADO",
            detalles = new[] { new { productoID = 1, cantidad = 4 } }
        })).StatusCode);
        // The state-only contract remains available; cancellation returns the registered quantities once.
        for (var repeat = 0; repeat < 2; repeat++)
            Assert.Equal(HttpStatusCode.OK, (await staff.PutAsJsonAsync($"/api/ventas/{id}", new
            {
                estado = "CANCELADO"
            })).StatusCode);
        Assert.Equal(10, await Stock(connection));
        Assert.Equal(5, await Stock(connection, product: 2));
        Assert.Equal(HttpStatusCode.BadRequest, (await staff.PutAsJsonAsync($"/api/ventas/{id}", new
        {
            estado = "PENDIENTE"
        })).StatusCode);
        var canceled = (await staff.GetFromJsonAsync<VentaGetDTO>($"/api/ventas/{id}"))!;
        Assert.Equal(3, canceled.Detalles.Single(d => d.Producto.ProductoID == 1).Cantidad);
    }

    [PostgresFact]
    public async Task Failed_sale_payment_rolls_back_additions_removals_quantities_totals_stock_and_logs()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var staff = await Login(factory);
        var request = Sale();
        request.Detalles.Add(new()
        {
            ProductoID = 2,
            Cantidad = 1
        });
        var id = await CreateSale(staff, connection, request);
        int logCount;
        await using (var db = postgres.Context(connection))
            logCount = await db.Logs.CountAsync();
        // Product 1 is removed, product 2 changes quantity and payment fails for insufficient stock.
        Assert.Equal(HttpStatusCode.BadRequest, (await staff.PutAsJsonAsync($"/api/ventas/{id}", new
        {
            estado = "PAGADO",
            detalles = new[] { new { productoID = 2, cantidad = 6 } }
        })).StatusCode);
        var unchanged = (await staff.GetFromJsonAsync<VentaGetDTO>($"/api/ventas/{id}"))!;
        Assert.Equal("PENDIENTE", unchanged.Estado);
        Assert.Equal(380m, unchanged.Total);
        Assert.Equal(2, unchanged.Detalles.Count);
        Assert.Equal(2, unchanged.Detalles.Single(d => d.Producto.ProductoID == 1).Cantidad);
        Assert.Equal(1, unchanged.Detalles.Single(d => d.Producto.ProductoID == 2).Cantidad);
        Assert.Equal(10, await Stock(connection));
        Assert.Equal(5, await Stock(connection, product: 2));
        await using (var db = postgres.Context(connection))
            Assert.Equal(logCount, await db.Logs.CountAsync());
        // Failure after stock calculation must also roll back new details and log records.
        await using (var db = postgres.Context(connection))
        {
            await db.Database.ExecuteSqlRawAsync("CREATE FUNCTION reject_sale_edit() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test failure'; END $$; CREATE TRIGGER reject_sale_edit BEFORE UPDATE ON venta FOR EACH ROW EXECUTE FUNCTION reject_sale_edit();");
        }
        Assert.False((await staff.PutAsJsonAsync($"/api/ventas/{id}", new
        {
            estado = "PAGADO",
            detalles = new[] { new { productoID = 1, cantidad = 3 } }
        })).IsSuccessStatusCode);
        unchanged = (await staff.GetFromJsonAsync<VentaGetDTO>($"/api/ventas/{id}"))!;
        Assert.Equal(380m, unchanged.Total);
        Assert.Equal("PENDIENTE", unchanged.Estado);
        Assert.Equal(2, unchanged.Detalles.Count);
        Assert.Equal(10, await Stock(connection));
        await using (var db = postgres.Context(connection))
            Assert.Equal(logCount, await db.Logs.CountAsync());
    }

    [PostgresFact]
    public async Task Sale_edit_rejects_invalid_lines_other_branches_and_customers_but_admin_uses_sale_branch()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var staff = await Login(factory);
        using var otherBranch = await Login(factory, 3);
        using var customer = await CustomerLogin(factory);
        using var admin = await Login(factory, 1);
        var id = await CreateSale(staff, connection);
        var edit = new
        {
            estado = "PENDIENTE",
            detalles = new[] { new { productoID = 1, cantidad = 3 } }
        };
        foreach (var forbidden in new[] { customer, otherBranch })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await forbidden.PutAsJsonAsync($"/api/ventas/{id}", edit)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await forbidden.GetAsync($"/api/ventas/{id}")).StatusCode);
        }
        foreach (var invalid in new[] {
            Array.Empty<ProductoCantidadDTO>(), new[] { new ProductoCantidadDTO { ProductoID = 1, Cantidad = 0 } },
            new[] { new ProductoCantidadDTO { ProductoID = 1, Cantidad = 1 }, new ProductoCantidadDTO { ProductoID = 1, Cantidad = 2 } },
            Enumerable.Range(1, 101).Select(i => new ProductoCantidadDTO { ProductoID = i, Cantidad = 1 }).ToArray()
        })
            Assert.Equal(HttpStatusCode.BadRequest, (await staff.PutAsJsonAsync($"/api/ventas/{id}", new
            {
                estado = "PENDIENTE",
                detalles = invalid
            })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await staff.PutAsJsonAsync($"/api/ventas/{id}", new
        {
            estado = "PENDIENTE",
            detalles = new[] { new { productoID = 999, cantidad = 1 } }
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync($"/api/ventas/{id}", edit)).StatusCode);
        using var branchTwo = await Login(factory, 3);
        // Seed stock for branch 2, then edit from an administrator whose own branch is 1.
        await using (var db = postgres.Context(connection))
        {
            (await db.Inventarios.SingleAsync(i => i.ProductoID == 1 && i.SucursalID == 2)).Stock = 5;
            await db.SaveChangesAsync();
        }
        var otherId = await CreateSale(branchTwo, connection, Sale(branch: 2));
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync($"/api/ventas/{otherId}", new
        {
            estado = "PAGADO",
            sucursalID = 1,
            detalles = new[] { new { productoID = 1, cantidad = 3 } }
        })).StatusCode);
        Assert.Equal(2, await Stock(connection, 2));
        Assert.Equal(10, await Stock(connection));
    }
}