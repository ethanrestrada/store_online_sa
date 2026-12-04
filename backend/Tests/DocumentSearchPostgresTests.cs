using System.Net;
using System.Net.Http.Json;
using Common.DTOs;
using Common.Shared;
using Entities.Cotizaciones;
using Entities.Pedidos;
using Entities.Ventas;
using Xunit;

namespace StoreOnline.Tests;

public sealed partial class CommercePostgresTests
{
    [PostgresFact]
    public async Task Document_search_combines_filters_before_pagination_and_preserves_actor_scope()
    {
        var connection = await Seed();
        await using (var db = postgres.Context(connection))
        {
            db.Clientes.Add(new Cliente
            {
                ClienteID = 2,
                Nombre = "Other buyer",
                NombreUsuario = "buyer2",
                Contrasena = Hash,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            });
            var rows = new[] {
                (1, 1, new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc)),
                (1, 1, new DateTime(2026, 7, 1, 23, 59, 59, DateTimeKind.Utc)),
                (1, 1, new DateTime(2026, 7, 2, 0, 0, 0, DateTimeKind.Utc)),
                (1, 2, new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc)),
                (2, 1, new DateTime(2026, 7, 1, 12, 0, 0, DateTimeKind.Utc)) };
            foreach (var (client, branch, date) in rows)
            {
                db.Pedidos.Add(new Pedido { ClienteID = client, SucursalID = branch, Fecha = date, SolicitudID = Guid.NewGuid() });
                db.Cotizaciones.Add(new Cotizacion { ClienteID = client, SucursalID = branch, Fecha = date, Estado = "BORRADOR" });
            }
            await db.SaveChangesAsync();
        }
        using var factory = new CommerceApiFactory(connection);
        using var admin = await Login(factory, 1);
        using var manager = await Login(factory, 2);
        using var customer = await LoginCustomer(factory);
        foreach (var endpoint in new[] { "pedidos", "cotizaciones" })
        {
            var state = endpoint == "pedidos" ? "PENDIENTE" : "BORRADOR";
            var filter = $"estado={state}&busqueda=cLiEnT&fechaDesde=2026-07-01&fechaHasta=2026-07-01&sucursalId=1&pageSize=1";
            var first = (await admin.GetFromJsonAsync<PagedResult<System.Text.Json.JsonElement>>($"/api/{endpoint}?{filter}"))!;
            Assert.Equal(2, first.TotalCount);
            Assert.Equal(2, first.TotalPages);
            Assert.Single(first.Items);
            var second = (await admin.GetFromJsonAsync<PagedResult<System.Text.Json.JsonElement>>($"/api/{endpoint}?{filter}&pageNumber=2"))!;
            var key = endpoint == "pedidos" ? "pedidoID" : "cotizacionID";
            Assert.NotEqual(first.Items.Single().GetProperty(key).GetInt32(), second.Items.Single().GetProperty(key).GetInt32());
            var id = first.Items.Single().GetProperty(key).GetInt32();
            var exact = (await admin.GetFromJsonAsync<PagedResult<System.Text.Json.JsonElement>>($"/api/{endpoint}?busqueda=%23{id}"))!;
            Assert.Equal(1, exact.TotalCount);
            var otherBranch = (await admin.GetFromJsonAsync<PagedResult<System.Text.Json.JsonElement>>($"/api/{endpoint}?sucursalId=2"))!;
            Assert.Equal(1, otherBranch.TotalCount);
            Assert.Equal(HttpStatusCode.Forbidden, (await manager.GetAsync($"/api/{endpoint}?sucursalId=2&busqueda=client")).StatusCode);
            var own = (await manager.GetFromJsonAsync<PagedResult<System.Text.Json.JsonElement>>($"/api/{endpoint}?busqueda=client"))!;
            Assert.Equal(3, own.TotalCount);
            Assert.All(own.Items, item => Assert.Equal(1, item.GetProperty("sucursalID").GetInt32()));
            var privateList = (await customer.GetFromJsonAsync<PagedResult<System.Text.Json.JsonElement>>($"/api/{endpoint}?busqueda=Other"))!;
            Assert.Equal(0, privateList.TotalCount);
            var none = (await admin.GetFromJsonAsync<PagedResult<System.Text.Json.JsonElement>>($"/api/{endpoint}?busqueda=missing"))!;
            Assert.Equal(0, none.TotalCount);
            foreach (var invalid in new[] { "fechaDesde=2026-07-02&fechaHasta=2026-07-01", "fechaDesde=bad", "sucursalId=0", "busqueda=" + new string('a', 101) })
                Assert.Equal(HttpStatusCode.BadRequest, (await admin.GetAsync($"/api/{endpoint}?{invalid}")).StatusCode);
        }
    }
}