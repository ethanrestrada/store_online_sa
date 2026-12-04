using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Common.DTOs;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace StoreOnline.Tests;

public sealed partial class CommercePostgresTests
{
    private static async Task<HttpClient> CustomerLogin(CommerceApiFactory factory, string name = "client")
    {
        var client = factory.CreateClient(new()
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        var response = await client.PostAsJsonAsync("/api/Clientes/login", new LoginDTO { NombreUsuario = name, Contrasena = SecurityApiFactory.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new("Bearer", body.GetProperty("token").GetString());
        return client;
    }
    private static PedidoPostDTO Order(Guid? key = null, int branch = 1, int quantity = 2) => new()
    {
        SolicitudID = key ?? Guid.NewGuid(),
        SucursalID = branch,
        Detalles = [new() { ProductoID = 1, Cantidad = quantity }]
    };
    private static async Task<PedidoGetDTO> SendOrder(HttpClient client, PedidoPostDTO request)
    {
        var response = await client.PostAsJsonAsync("/api/pedidos", request);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        return (await response.Content.ReadFromJsonAsync<PedidoGetDTO>())!;
    }

    [PostgresFact]
    public async Task Storefront_public_queries_return_only_active_customer_facing_data_and_keep_private_routes_closed()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var anonymous = factory.CreateClient(new()
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        using var customer = await CustomerLogin(factory);
        await using (var db = postgres.Context(connection))
        {
            (await db.Sucursales.SingleAsync(s => s.SucursalID == 3)).Activo = false;
            (await db.Productos.SingleAsync(p => p.ProductoID == 2)).Activo = false;
            await db.SaveChangesAsync();
        }
        foreach (var client in new[] { anonymous, customer })
        {
            var branches = await client.GetFromJsonAsync<JsonElement>("/api/tienda/sucursales");
            Assert.Equal(2, branches.GetArrayLength());
            Assert.Equal(new[] { "nombre", "sucursalID" }, branches[0].EnumerateObject().Select(p => p.Name).Order().ToArray());
            var availability = await client.GetFromJsonAsync<JsonElement>("/api/tienda/productos/1/disponibilidad");
            Assert.Single(availability.EnumerateArray());
            Assert.Equal(1, availability[0].GetProperty("sucursalID").GetInt32());
            var stockResponse = await client.PostAsJsonAsync("/api/tienda/sucursales/1/disponibilidad", new[] { 1, 2, 999 });
            Assert.Equal(HttpStatusCode.OK, stockResponse.StatusCode);
            var stock = (await stockResponse.Content.ReadFromJsonAsync<DisponibilidadTiendaDTO[]>())!;
            Assert.Equal(10, stock[0].Stock);
            Assert.Equal(90m, stock[0].PrecioUnitario);
            Assert.Equal(0, stock[1].Stock);
            Assert.Equal(0, stock[2].Stock);
            var products = await client.GetFromJsonAsync<JsonElement>("/api/tienda/productos?sucursalId=1&busqueda=Product");
            Assert.Single(products.EnumerateArray());
            Assert.Equal(90m, products[0].GetProperty("promocion").GetProperty("precioFinal").GetDecimal());
            Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/tienda/productos?sucursalId=3")).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/tienda/sucursales/1/disponibilidad", Enumerable.Repeat(1, 101))).StatusCode);
            foreach (var route in new[] { "/api/sucursales/buscar", "/api/inventarios/producto/1", "/api/productos/cotizacion-buscar?sucursalId=1" })
                Assert.Equal(client == anonymous ? HttpStatusCode.Unauthorized : HttpStatusCode.Forbidden, (await client.GetAsync(route)).StatusCode);
        }
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.PostAsJsonAsync("/api/ventas", Sale())).StatusCode);
    }

    [PostgresFact]
    public async Task Customer_orders_use_token_owner_server_prices_and_idempotency_without_moving_stock()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await CustomerLogin(factory);
        using var employee = await Login(factory);
        var key = Guid.NewGuid();
        var response = await customer.PostAsJsonAsync("/api/pedidos", new
        {
            solicitudID = key,
            sucursalID = 1,
            clienteID = 999,
            usuarioID = 999,
            totalEstimado = 0.01m,
            estado = "CONVERTIDO",
            detalles = new[] { new { productoID = 1, cantidad = 2, precioUnitario = 0.01m } }
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var order = (await response.Content.ReadFromJsonAsync<PedidoGetDTO>())!;
        Assert.Equal(1, order.ClienteID);
        Assert.Equal(180m, order.TotalEstimado);
        Assert.Equal("PENDIENTE", order.Estado);
        var repeated = await SendOrder(customer, Order(key));
        Assert.Equal(order.PedidoID, repeated.PedidoID);
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PostAsJsonAsync("/api/pedidos", Order(key, quantity: 3))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.PostAsJsonAsync("/api/pedidos", Order())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/convertir", new
        {
        })).StatusCode);
        Assert.Equal(10, await Stock(connection));
        await using var db = postgres.Context(connection);
        Assert.Equal(1, await db.Pedidos.CountAsync());
        Assert.Equal(0, await db.Ventas.CountAsync());
    }

    [PostgresFact]
    public async Task Orders_are_isolated_by_customer_and_branch_and_pending_cancellation_is_idempotent()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        await using (var db = postgres.Context(connection))
        {
            db.Clientes.Add(new Cliente { ClienteID = 2, NombreUsuario = "other", Nombre = "Other", Contrasena = Hash, Activo = true });
            await db.SaveChangesAsync();
        }
        using var owner = await CustomerLogin(factory);
        using var other = await CustomerLogin(factory, "other");
        using var wrongBranch = await Login(factory, 3);
        using var admin = await Login(factory, 1);
        var order = await SendOrder(owner, Order());
        foreach (var client in new[] { other, wrongBranch })
        {
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/api/pedidos/{order.PedidoID}")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/anular", new
            {
            })).StatusCode);
        }
        // Customers cannot replace the token owner via query parameters.
        var otherList = await other.GetFromJsonAsync<JsonElement>("/api/pedidos?clienteID=1&sucursalID=1");
        Assert.Equal(0, otherList.GetProperty("totalCount").GetInt32());
        // An explicit foreign branch is forbidden; omitting it lists the manager's own branch.
        Assert.Equal(HttpStatusCode.Forbidden, (await wrongBranch.GetAsync("/api/pedidos?sucursalID=1")).StatusCode);
        var ownBranchList = await wrongBranch.GetFromJsonAsync<JsonElement>("/api/pedidos");
        Assert.Equal(0, ownBranchList.GetProperty("totalCount").GetInt32());
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync($"/api/pedidos/{order.PedidoID}")).StatusCode);
        for (var i = 0; i < 2; i++)
            Assert.Equal(HttpStatusCode.OK, (await owner.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/anular", new
            {
            })).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/convertir", new
        {
        })).StatusCode);
        Assert.Equal(10, await Stock(connection));
    }

    [PostgresFact]
    public async Task Order_conversion_is_atomic_and_concurrent_retries_create_one_repriced_pending_sale()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await CustomerLogin(factory);
        using var staff = await Login(factory);
        using var outsider = await Login(factory, 3);
        var order = await SendOrder(customer, Order());
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/convertir", new
        {
        })).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            (await db.Productos.SingleAsync(p => p.ProductoID == 1)).PrecioUnitario = 200;
            await db.SaveChangesAsync();
        }
        var responses = await Task.WhenAll(Enumerable.Range(0, 2).Select(_ => staff.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/convertir", new { })));
        foreach (var response in responses)
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        int saleId;
        await using (var db = postgres.Context(connection))
        {
            var sale = await db.Ventas.SingleAsync();
            saleId = sale.VentaID;
            Assert.Equal(360m, sale.Total);
            Assert.Equal("PENDIENTE", sale.Estado);
            Assert.Equal(2, sale.UsuarioID);
            var stored = await db.Pedidos.SingleAsync();
            Assert.Equal(saleId, stored.VentaID);
            Assert.Equal("CONVERTIDO", stored.Estado);
        }
        Assert.Equal(10, await Stock(connection));
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/anular", new
        {
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await SaleState(staff, saleId, "PAGADO")).StatusCode);
        Assert.Equal(8, await Stock(connection));
    }

    [PostgresFact]
    public async Task Invalid_orders_and_failed_conversion_leave_no_partial_sale_or_stock_movement()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await CustomerLogin(factory);
        using var admin = await Login(factory, 1);
        Assert.Equal(HttpStatusCode.BadRequest, (await customer.PostAsJsonAsync("/api/pedidos", Order(Guid.Empty))).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PostAsJsonAsync("/api/pedidos", Order(quantity: 11))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await customer.PostAsJsonAsync("/api/pedidos", Order(branch: 999))).StatusCode);
        var order = await SendOrder(customer, Order(branch: 3));
        await using (var db = postgres.Context(connection))
        {
            (await db.Inventarios.SingleAsync(i => i.SucursalID == 3 && i.ProductoID == 1)).Stock = 0;
            await db.SaveChangesAsync();
        }
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/convertir", new
        {
        })).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(0, await db.Ventas.CountAsync());
            Assert.Equal("PENDIENTE", (await db.Pedidos.SingleAsync()).Estado);
            (await db.Inventarios.SingleAsync(i => i.SucursalID == 3 && i.ProductoID == 1)).Stock = 7;
            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlRawAsync("CREATE FUNCTION reject_order() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test failure'; END $$; CREATE TRIGGER reject_order BEFORE UPDATE ON pedido FOR EACH ROW EXECUTE FUNCTION reject_order();");
        }
        Assert.False((await admin.PostAsJsonAsync($"/api/pedidos/{order.PedidoID}/convertir", new
        {
        })).IsSuccessStatusCode);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(0, await db.Ventas.CountAsync());
            Assert.Equal(0, await db.DetallesVenta.CountAsync());
            Assert.Equal(0, await db.Logs.CountAsync(l => l.Accion == "Registro de Venta"));
            Assert.Null((await db.Pedidos.SingleAsync()).VentaID);
        }
        Assert.Equal(7, await Stock(connection, 3));
    }
}