using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Common.DTOs;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace StoreOnline.Tests;

public sealed partial class CommercePostgresTests
{
    private static ProductoAlterDTO ProductEdit(string name, int stock, int branch = 1) => new()
    {
        Nombre = name,
        Descripcion = "Description",
        Sku = "SKU1",
        PrecioUnitario = 125,
        ImagenUrl = "https://example.test/product.png",
        MarcaID = 1,
        CategoriaProductoID = 1,
        Inventario = new ProductoInventarioDTO { SucursalID = branch, Stock = stock }
    };
    [PostgresFact]
    public async Task Product_and_inventory_edit_commit_or_rollback_together_and_enforce_branch_access()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var staff = await Login(factory);
        Assert.Equal(HttpStatusCode.BadRequest, (await staff.PutAsJsonAsync("/api/productos/1", ProductEdit("Invalid stock", -1))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.PutAsJsonAsync("/api/productos/1", ProductEdit("Wrong branch", 5, 2))).StatusCode);
        await using (var db = postgres.Context(connection))
            Assert.Equal("Product 1", (await db.Productos.SingleAsync(p => p.ProductoID == 1)).Nombre);
        Assert.Equal(10, await Stock(connection));
        Assert.Equal(HttpStatusCode.OK, (await staff.PutAsJsonAsync("/api/productos/1", ProductEdit("Updated", 7))).StatusCode);
        Assert.Equal(7, await Stock(connection));
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal("Updated", (await db.Productos.SingleAsync(p => p.ProductoID == 1)).Nombre);
            await db.Database.ExecuteSqlRawAsync("CREATE FUNCTION reject_inventory_edit() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test failure'; END $$; CREATE TRIGGER reject_inventory_edit BEFORE UPDATE ON inventario FOR EACH ROW EXECUTE FUNCTION reject_inventory_edit();");
        }
        Assert.False((await staff.PutAsJsonAsync("/api/productos/1", ProductEdit("Should rollback", 4))).IsSuccessStatusCode);
        await using (var db = postgres.Context(connection))
            Assert.Equal("Updated", (await db.Productos.SingleAsync(p => p.ProductoID == 1)).Nombre);
        Assert.Equal(7, await Stock(connection));
    }

    [PostgresFact]
    public async Task Promotion_metadata_and_associations_are_saved_atomically_without_duplicate_links()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var staff = await Login(factory);
        PromocionDTO Edit(string name, params int[] ids) => new()
        {
            Nombre = name,
            TipoDescuento = "PORCENTAJE",
            ValorDescuento = 15,
            FechaInicio = DateTime.UtcNow.AddDays(-1),
            FechaFin = DateTime.UtcNow.AddDays(1),
            Productos = ids.Select(id => new PromocionProductoDTO { ProductoID = id }).ToList()
        };
        Assert.Equal(HttpStatusCode.BadRequest, (await staff.PutAsJsonAsync("/api/promociones/1", Edit("Broken", 2, 999))).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal("Ten percent", (await db.Promociones.SingleAsync()).Nombre);
            Assert.True((await db.ProductosPromocion.SingleAsync()).Activo);
        }
        Assert.Equal(HttpStatusCode.OK, (await staff.PutAsJsonAsync("/api/promociones/1", Edit("Updated", 2))).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await staff.PutAsJsonAsync("/api/promociones/1", Edit("Updated", 2))).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(2, await db.ProductosPromocion.CountAsync());
            Assert.False((await db.ProductosPromocion.SingleAsync(p => p.ProductoID == 1)).Activo);
            Assert.True((await db.ProductosPromocion.SingleAsync(p => p.ProductoID == 2)).Activo);
        }
        Assert.Equal(HttpStatusCode.BadRequest, (await staff.PutAsJsonAsync("/api/promociones/1", Edit("Repeated", 1, 1))).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await staff.PutAsJsonAsync("/api/promociones/1", Edit("Reactivated", 1))).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(2, await db.ProductosPromocion.CountAsync());
            Assert.True((await db.ProductosPromocion.SingleAsync(p => p.ProductoID == 1)).Activo);
        }
    }

    [PostgresFact]
    public async Task Maintenance_rejects_short_passwords_and_empty_edit_preserves_existing_password()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var admin = await Login(factory, 1);
        var user = new UsuarioAlterDTO { Nombre = "Staff", NombreUsuario = "user2", Email = "staff@example.test", ImagenUrl = "https://example.test/photo.png", RolID = 2, Contrasena = "short" };
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsJsonAsync("/api/usuarios/2", user)).StatusCode);
        user.Contrasena = "";
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync("/api/usuarios/2", user)).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            var saved = await db.Usuarios.SingleAsync(u => u.UsuarioID == 2);
            Assert.Equal(Hash, saved.Contrasena);
            Assert.Equal(user.ImagenUrl, saved.ImagenUrl);
        }
        var newUser = new UsuarioPostDTO { Nombre = "New", NombreUsuario = "newstaff", Email = "new@example.test", RolID = 2, SucursalID = 1, Contrasena = "123" };
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsJsonAsync("/api/usuarios", newUser)).StatusCode);
        var client = new ClienteDTO { Nombre = "Client", NombreUsuario = "client", Direccion = "Central", Telefono = "12345678", Email = "client@example.test", Contrasena = "123" };
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PutAsJsonAsync("/api/clientes/1", client)).StatusCode);
        client.NombreUsuario = "newclient";
        Assert.Equal(HttpStatusCode.BadRequest, (await admin.PostAsJsonAsync("/api/clientes", client)).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(4, await db.Usuarios.CountAsync());
            Assert.Equal(1, await db.Clientes.CountAsync());
            Assert.Equal(Hash, (await db.Clientes.SingleAsync()).Contrasena);
        }
    }

    [PostgresFact]
    public async Task Administrative_lifecycle_and_category_branch_maintenance_respect_roles_and_visibility()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var admin = await Login(factory, 1);
        using var manager = await Login(factory);
        using var customer = await CustomerLogin(factory);
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync("/api/categorias/administracion")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await manager.PostAsJsonAsync("/api/sucursales", new SucursalDTO())).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await manager.PostAsJsonAsync("/api/categorias", "New category")).StatusCode);
        var cats = await manager.GetFromJsonAsync<JsonElement>("/api/categorias/administracion?filtro=todos");
        Assert.Equal(2, cats.GetProperty("totalCount").GetInt32());
        foreach (var (entity, id) in new[] { ("productos", 1), ("promociones", 1), ("marcas", 1), ("clientes", 1), ("usuarios", 3), ("sucursales", 2), ("categorias", 1) })
        {
            Assert.Equal(HttpStatusCode.OK, (await admin.PatchAsync($"/api/{entity}/{id}/desactivar", null)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.PatchAsync($"/api/{entity}/{id}/activar", null)).StatusCode);
        }
        Assert.Equal(HttpStatusCode.Forbidden, (await manager.PatchAsync("/api/usuarios/3/desactivar", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await manager.PatchAsync("/api/sucursales/2/desactivar", null)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await manager.PatchAsync("/api/categorias/1/desactivar", null)).StatusCode);
        cats = await manager.GetFromJsonAsync<JsonElement>("/api/categorias/administracion?filtro=inactivo");
        Assert.False(Assert.Single(cats.GetProperty("items").EnumerateArray()).GetProperty("activo").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/sucursales", new SucursalDTO
        {
            Nombre = "New branch",
            Direccion = "Central",
            Telefono = "12345678",
            Email = "branch@example.test",
            ImagenUrl = "https://example.test/branch.png"
        })).StatusCode);
        var branches = await admin.GetFromJsonAsync<JsonElement>("/api/sucursales?filtro=todos");
        Assert.Equal(4, branches.GetProperty("totalCount").GetInt32());
        Assert.True(branches.GetProperty("items")[0].TryGetProperty("activo", out _));
    }
}