using System.Net;
using System.Net.Http.Json;
using Common.DTOs;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;
using Xunit;

namespace StoreOnline.Tests;

public sealed partial class CommercePostgresTests
{
    [PostgresFact]
    public async Task Legacy_cart_branch_constraint_is_relaxed_without_losing_data_or_foreign_keys()
    {
        var connection = await Seed();
        await using (var db = postgres.Context(connection))
        {
            await db.GetService<IMigrator>().MigrateAsync("20261204063352_CustomerOrders");
            db.Clientes.Add(new Cliente
            {
                ClienteID = 2,
                NombreUsuario = "legacy",
                Nombre = "Legacy customer",
                Contrasena = Hash,
                Activo = true,
                FechaRegistro = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlRawAsync("""
                ALTER TABLE carrito ADD COLUMN sucursal_id integer NOT NULL REFERENCES sucursal(sucursal_id);
                INSERT INTO carrito (cliente_id, fecha_creacion, total, sucursal_id)
                VALUES (2, now(), 0, 1);
                """);
            var error = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync("""
                INSERT INTO carrito (cliente_id, fecha_creacion, total) VALUES (1, now(), 0);
                """));
            Assert.Equal(PostgresErrorCodes.NotNullViolation, error.SqlState);
            Assert.Equal("sucursal_id", error.ColumnName);

            await db.Database.MigrateAsync();
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());
            Assert.Equal(1, await db.Database.SqlQueryRaw<int>(
                "SELECT sucursal_id AS \"Value\" FROM carrito WHERE cliente_id = 2").SingleAsync());
            var foreignKeyError = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync(
                "UPDATE carrito SET sucursal_id = 999 WHERE cliente_id = 2"));
            Assert.Equal(PostgresErrorCodes.ForeignKeyViolation, foreignKeyError.SqlState);
        }

        using var factory = new CommerceApiFactory(connection);
        using var customer = await LoginCustomer(factory);
        using var response = await customer.PostAsJsonAsync("/api/Carritos/actual/importar", new
        {
            detalles = new[] { new { productoID = 1, cantidad = 2 } }
        });
        Assert.True(response.StatusCode == HttpStatusCode.OK, await response.Content.ReadAsStringAsync());
        var cart = (await response.Content.ReadFromJsonAsync<CarritoGetDTO>())!;
        Assert.Equal(180m, cart.Total);
        await using var persisted = postgres.Context(connection);
        Assert.Equal(2, await persisted.Carritos.CountAsync());
        Assert.Null(await persisted.Database.SqlQueryRaw<int?>(
            "SELECT sucursal_id AS \"Value\" FROM carrito WHERE cliente_id = 1").SingleAsync());
        Assert.Equal(2, (await persisted.Carritos.Include(c => c.Detalles)
            .SingleAsync(c => c.ClienteID == 1)).Detalles.Single().Cantidad);
    }
}