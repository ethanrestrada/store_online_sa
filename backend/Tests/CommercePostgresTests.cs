using Common.Utils;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Common.DTOs;
using Business.Interfaces.Usuarios;
using Business.Utils;
using Entities.Productos;
using Entities.Sucursales;
using Entities.Usuarios;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace StoreOnline.Tests;

public sealed partial class CommercePostgresTests(PostgresFixture postgres) : IClassFixture<PostgresFixture>
{
    private static readonly string Hash = PasswordHasher.HashPassword(SecurityApiFactory.Password);
    private async Task<string> Seed()
    {
        var connection = postgres.NewConnection();
        await using var db = postgres.Context(connection);
        await db.Database.MigrateAsync();
        db.Roles.AddRange(new Rol { RolID = 1, Nombre = "Administrador" }, new Rol { RolID = 2, Nombre = "Gerente" });
        db.Sucursales.AddRange(Enumerable.Range(1, 3).Select(id => new Sucursal { SucursalID = id, Nombre = $"Branch {id}", Activo = true }));
        db.Usuarios.AddRange(Enumerable.Range(1, 4).Select(id => new Usuario
        {
            UsuarioID = id,
            NombreUsuario = $"user{id}",
            Nombre = $"User {id}",
            Contrasena = Hash,
            Activo = true,
            RolID = id == 1 ? 1 : 2,
            SucursalID = id <= 2 ? 1 : id - 1,
            CreadoEl = DateTime.UtcNow
        }));
        db.Clientes.Add(new Cliente { ClienteID = 1, NombreUsuario = "client", Contrasena = Hash, Nombre = "Client", Activo = true, FechaRegistro = DateTime.UtcNow });
        db.Marcas.Add(new Marca { MarcaID = 1, Nombre = "Brand", Activo = true });
        db.Categorias.Add(new CategoriaProducto { CategoriaProductoID = 1, Nombre = "Category", Activo = true });
        db.Productos.AddRange(Enumerable.Range(1, 2).Select(id => new Producto
        {
            ProductoID = id,
            Nombre = $"Product {id}",
            Sku = $"SKU{id}",
            PrecioUnitario = id * 100m,
            Activo = true,
            MarcaID = 1,
            CategoriaProductoID = 1,
            CreadoEl = DateTime.UtcNow
        }));
        db.Promociones.Add(new Promocion
        {
            PromocionID = 1,
            Nombre = "Ten percent",
            Activo = true,
            TipoDescuento = "PORCENTAJE",
            ValorDescuento = 10m,
            FechaInicio = DateTime.UtcNow.AddDays(-1),
            FechaFin = DateTime.UtcNow.AddDays(1)
        });
        db.ProductosPromocion.Add(new PromocionProducto { ProductoID = 1, PromocionID = 1, Activo = true });
        db.Inventarios.AddRange(new Inventario { ProductoID = 1, SucursalID = 1, Stock = 10, Activo = true },
            new Inventario { ProductoID = 2, SucursalID = 1, Stock = 5, Activo = true },
            new Inventario { ProductoID = 1, SucursalID = 2, Stock = 0, Activo = true },
            new Inventario { ProductoID = 1, SucursalID = 3, Stock = 7, Activo = true });
        await db.SaveChangesAsync();
        await db.Database.OpenConnectionAsync();
        using var identifiers = new Npgsql.NpgsqlCommandBuilder();
        foreach (var (table, key) in new[]
        {
            ("rol", "rol_id"), ("sucursal", "sucursal_id"), ("usuario", "usuario_id"), ("cliente", "cliente_id"),
            ("marca", "marca_id"), ("categoria_producto", "categoria_producto_id"), ("producto", "producto_id"), ("promocion", "promocion_id")
        })
        {
            await using var command = db.Database.GetDbConnection().CreateCommand();
            command.CommandText = "SELECT setval(pg_get_serial_sequence(@table, @key), (SELECT MAX(" + identifiers.QuoteIdentifier(key) + ") FROM " + identifiers.QuoteIdentifier(table) + "), true)";
            command.Parameters.Add(new Npgsql.NpgsqlParameter("table", table));
            command.Parameters.Add(new Npgsql.NpgsqlParameter("key", key));
            await command.ExecuteNonQueryAsync();
        }
        await db.Database.CloseConnectionAsync();
        return connection;
    }
    private static async Task<HttpClient> Login(CommerceApiFactory factory, int user = 2)
    {
        var client = factory.CreateClient(new()
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        using var response = await client.PostAsJsonAsync("/api/Usuarios/login", new LoginDTO
        {
            NombreUsuario = $"user{user}",
            Contrasena = SecurityApiFactory.Password
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new("Bearer", body.GetProperty("token").GetString());
        return client;
    }
    private static VentaPostDTO Sale(int quantity = 2, int branch = 1) => new()
    {
        ClienteID = 1,
        SucursalID = branch,
        UsuarioID = 999,
        Total = 0.01m,
        Fecha = DateTime.UtcNow,
        Detalles = [new() { ProductoID = 1, Cantidad = quantity, PrecioUnitario = 0.01m, Subtotal = 0.01m, PrecioOriginal = 0.01m }]
    };
    private async Task<int> CreateSale(HttpClient client, string connection, VentaPostDTO? sale = null)
    {
        using var response = await client.PostAsJsonAsync("/api/Ventas", sale ?? Sale());
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        await using var db = postgres.Context(connection);
        return await db.Ventas.OrderByDescending(s => s.VentaID).Select(s => s.VentaID).FirstAsync();
    }
    private static Task<HttpResponseMessage> SaleState(HttpClient client, int id, string state) => client.PatchAsJsonAsync($"/api/Ventas/{id}/estado", state);
    private async Task<int> Stock(string connection, int branch = 1, int product = 1)
    {
        await using var db = postgres.Context(connection);
        return await db.Inventarios.Where(i => i.SucursalID == branch && i.ProductoID == product).Select(i => i.Stock).SingleAsync();
    }

    [PostgresFact]
    public async Task Prices_and_actor_come_from_server_and_state_effects_are_idempotent()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        var id = await CreateSale(client, connection);
        await using (var db = postgres.Context(connection))
        {
            var sale = await db.Ventas.Include(v => v.Detalles).SingleAsync();
            Assert.Equal(180m, sale.Total);
            Assert.Equal(2, sale.UsuarioID);
            Assert.Equal(90m, sale.Detalles.Single().PrecioUnitario);
            Assert.Equal(100m, sale.Detalles.Single().PrecioOriginal);
            Assert.Equal($"VTA-{sale.Fecha.Year}-{id:D6}", sale.Serie);
            Assert.All(await db.Logs.Where(l => l.VentaID == id).ToListAsync(), l => Assert.Equal(2, l.UsuarioID));
        }
        var search = await client.GetFromJsonAsync<JsonElement>("/api/Ventas?sucursalID=1&busqueda=VTA-");
        Assert.Equal(1, search.GetProperty("totalCount").GetInt32());
        Assert.Equal(HttpStatusCode.OK, (await SaleState(client, id, "PAGADO")).StatusCode);
        Assert.Equal(8, await Stock(connection));
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync($"/api/Ventas/{id}", new VentaPutDTO
        {
            Estado = "PAGADO",
            SucursalID = 3,
            UsuarioID = 999,
            Total = 0.01m
        })).StatusCode);
        Assert.Equal(8, await Stock(connection));
        Assert.Equal(7, await Stock(connection, 3));
        Assert.Equal(HttpStatusCode.BadRequest, (await SaleState(client, id, "PENDIENTE")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await SaleState(client, id, "CANCELADO")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await SaleState(client, id, "CANCELADO")).StatusCode);
        Assert.Equal(10, await Stock(connection));
        Assert.Equal(HttpStatusCode.BadRequest, (await SaleState(client, id, "PAGADO")).StatusCode);
        var pending = await CreateSale(client, connection);
        Assert.Equal(HttpStatusCode.OK, (await SaleState(client, pending, "CANCELADO")).StatusCode);
        Assert.Equal(10, await Stock(connection));
    }

    [PostgresFact]
    public async Task Other_branches_are_forbidden_for_documents_inventories_reports_and_creation()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var source = await Login(factory);
        using var outsider = await Login(factory, 4);
        var id = await CreateSale(source, connection);
        foreach (var route in new[] { $"/api/Ventas/{id}", $"/api/DetallesVenta/{id}",
            "/api/Inventarios/sucursal/1", "/api/Inventarios/producto-sucursal/1/1", "/api/Productos/top-vendidos?sucursalId=1",
            "/api/Productos/venta-buscar?sucursalID=1", "/api/Logs?sucursalId=1" })
            Assert.True((await outsider.GetAsync(route)).StatusCode == HttpStatusCode.Forbidden, route);
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.PostAsJsonAsync("/api/Ventas", Sale())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await SaleState(outsider, id, "PAGADO")).StatusCode);
        var inventory = await source.GetFromJsonAsync<JsonElement>("/api/Inventarios/producto/1");
        Assert.All(inventory.EnumerateArray(), i => Assert.Equal(1, i.GetProperty("sucursalID").GetInt32()));
        Assert.Equal(10, await Stock(connection));
    }

    [PostgresFact]
    public async Task Details_require_identity_recalculate_totals_and_cannot_edit_paid_sales()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        var id = await CreateSale(client, connection);
        int lineId;
        await using (var db = postgres.Context(connection))
            lineId = await db.DetallesVenta.Select(d => d.DetalleVentaID).SingleAsync();
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync("/api/DetallesVenta", new[]
            { new DetalleVentaDTO { VentaID = id, Cantidad = 3 } })).StatusCode);
        var edit = new[] { new DetalleVentaDTO { DetalleVentaID = lineId, VentaID = id, Cantidad = 3, PrecioUnitario = 1, Subtotal = 1 } };
        Assert.Equal(HttpStatusCode.OK, (await client.PutAsJsonAsync("/api/DetallesVenta", edit)).StatusCode);
        await using (var db = postgres.Context(connection))
            Assert.Equal(270m, (await db.Ventas.SingleAsync()).Total);
        Assert.Equal(HttpStatusCode.OK, (await SaleState(client, id, "PAGADO")).StatusCode);
        Assert.Equal(7, await Stock(connection));
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync("/api/DetallesVenta", edit)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PatchAsJsonAsync("/api/DetallesVenta/desactivar", new[] { lineId })).StatusCode);
        Assert.Equal(7, await Stock(connection));
    }

    [PostgresFact]
    public async Task Insufficient_stock_rolls_back_the_whole_payment()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        var sale = Sale();
        sale.Detalles.Add(new()
        {
            ProductoID = 2,
            Cantidad = 999
        });
        var id = await CreateSale(client, connection, sale);
        Assert.Equal(HttpStatusCode.BadRequest, (await SaleState(client, id, "PAGADO")).StatusCode);
        Assert.Equal(10, await Stock(connection));
        Assert.Equal(5, await Stock(connection, product: 2));
        await using var db = postgres.Context(connection);
        Assert.Equal("PENDIENTE", (await db.Ventas.SingleAsync()).Estado);
    }

    [PostgresFact]
    public async Task Concurrent_payments_do_not_oversell_and_retry_the_complete_transaction()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        await using (var db = postgres.Context(connection))
        {
            (await db.Inventarios.SingleAsync(i => i.SucursalID == 1 && i.ProductoID == 1)).Stock = 3;
            await db.SaveChangesAsync();
        }
        var first = await CreateSale(client, connection);
        var second = await CreateSale(client, connection);
        var responses = await Task.WhenAll(SaleState(client, first, "PAGADO"), SaleState(client, second, "PAGADO"));
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.BadRequest);
        Assert.Equal(1, await Stock(connection));
        await using var verify = postgres.Context(connection);
        Assert.Equal(1, await verify.Ventas.CountAsync(v => v.Estado == "PAGADO"));
    }

    [PostgresFact]
    public async Task Concurrent_creations_have_unique_persisted_series()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        const int rounds = 5;
        for (var round = 0; round < rounds; round++)
        {
            var responses = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => client.PostAsJsonAsync("/api/Ventas", Sale(1))));
            foreach (var response in responses)
            {
                using (response)
                    Assert.True(response.IsSuccessStatusCode,
                        $"Round {round + 1}: {await response.Content.ReadAsStringAsync()}\n{string.Join(Environment.NewLine, factory.Errors)}");
            }
        }
        await using var db = postgres.Context(connection);
        Assert.Equal(8 * rounds, await db.Ventas.CountAsync());
        Assert.Equal(8 * rounds, await db.Ventas.Select(v => v.Serie).Distinct().CountAsync());
        var sales = await db.Ventas.Include(v => v.Detalles).ToListAsync();
        Assert.All(sales, sale =>
        {
            Assert.Equal($"VTA-{sale.Fecha.Year}-{sale.VentaID:D6}", sale.Serie);
            Assert.Equal(90m, sale.Total);
            Assert.Equal(1, sale.Detalles.Single().Cantidad);
        });
        Assert.Equal(8 * rounds, await db.DetallesVenta.CountAsync());
        Assert.Equal(8 * rounds, await db.Logs.CountAsync(l => l.Accion == "Registro de Venta"));
        Assert.Equal(10, await Stock(connection));
    }

    [PostgresFact]
    public async Task Commit_conflicts_retry_the_complete_operation_in_a_new_transaction()
    {
        foreach (var sqlState in new[] { "40001", "40P01" })
        {
            var connection = postgres.NewConnection();
            await using var db = postgres.Context(connection);
            await db.Database.MigrateAsync();
            await InstallCommitFailure(db, sqlState, failOnce: true);
            var session = new Data.Repositories.Implementations.CommerceSession(db,
                Microsoft.Extensions.Logging.Abstractions.NullLogger<Data.Repositories.Implementations.CommerceSession>.Instance);
            var transactions = new List<Guid>();
            await session.ExecuteAsync(async () =>
            {
                Assert.Empty(db.ChangeTracker.Entries());
                transactions.Add(db.Database.CurrentTransaction!.TransactionId);
                db.Marcas.Add(new Marca { Nombre = "Committed once", Activo = true });
                await session.SaveAsync();
                // The deferred trigger fails at COMMIT, after this operation returns.
            });
            Assert.Equal(2, transactions.Count);
            Assert.Equal(2, transactions.Distinct().Count());
            Assert.Null(db.Database.CurrentTransaction);
            await using var verify = postgres.Context(connection);
            Assert.Equal("Committed once", (await verify.Marcas.SingleAsync()).Nombre);
        }
    }

    [PostgresFact]
    public async Task Nonretryable_commit_failure_preserves_original_error_and_context_can_be_reused()
    {
        var connection = postgres.NewConnection();
        await using var db = postgres.Context(connection);
        await db.Database.MigrateAsync();
        await InstallCommitFailure(db, "23514", failOnce: false);
        var session = new Data.Repositories.Implementations.CommerceSession(db,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<Data.Repositories.Implementations.CommerceSession>.Instance);
        var calls = 0;
        var error = await Assert.ThrowsAsync<Npgsql.PostgresException>(() => session.ExecuteAsync(async () =>
        {
            calls++;
            db.Marcas.Add(new Marca { Nombre = "Must roll back", Activo = true });
            await session.SaveAsync();
        }));
        Assert.Equal("23514", error.SqlState);
        Assert.Equal("forced commit failure", error.MessageText);
        Assert.Equal(1, calls);
        Assert.Empty(db.ChangeTracker.Entries());
        Assert.Null(db.Database.CurrentTransaction);
        await using (var verify = postgres.Context(connection))
            Assert.Empty(await verify.Marcas.ToListAsync());
        await db.Database.ExecuteSqlRawAsync("DROP TRIGGER fail_at_commit ON marca");
        await session.ExecuteAsync(() =>
        {
            db.Marcas.Add(new Marca { Nombre = "Recovered", Activo = true });
            return Task.CompletedTask;
        });
        Assert.Equal("Recovered", (await db.Marcas.AsNoTracking().SingleAsync()).Nombre);
    }

    [PostgresFact]
    public async Task Persistent_commit_conflict_stops_retrying_and_preserves_original_error()
    {
        var connection = postgres.NewConnection();
        await using var db = postgres.Context(connection);
        await db.Database.MigrateAsync();
        await InstallCommitFailure(db, "40001", failOnce: false);
        var session = new Data.Repositories.Implementations.CommerceSession(db,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<Data.Repositories.Implementations.CommerceSession>.Instance);
        var calls = 0;
        var error = await Assert.ThrowsAsync<Npgsql.PostgresException>(() => session.ExecuteAsync(() =>
        {
            calls++;
            Assert.Empty(db.ChangeTracker.Entries());
            db.Marcas.Add(new Marca { Nombre = "Must never commit", Activo = true });
            return Task.CompletedTask;
        }));
        Assert.Equal("40001", error.SqlState);
        Assert.Equal("forced commit failure", error.MessageText);
        Assert.Equal(8, calls);
        Assert.Empty(db.ChangeTracker.Entries());
        Assert.Null(db.Database.CurrentTransaction);
        await using var verify = postgres.Context(connection);
        Assert.Empty(await verify.Marcas.ToListAsync());
    }

    private static Task InstallCommitFailure(Data.AppDbContext db, string sqlState, bool failOnce)
    {
        // DDL cannot parameterize trigger bodies. Only these fixed test codes are allowed.
        if (sqlState is not ("40001" or "40P01" or "23514"))
            throw new ArgumentOutOfRangeException(nameof(sqlState));
        // The sequence survives rollback, making the first commit failure deterministic.
        var condition = failOnce ? "nextval('commit_attempt') = 1" : "true";
        var sql = $$"""
            CREATE SEQUENCE commit_attempt;
            CREATE FUNCTION fail_at_commit() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN
                IF {{condition}} THEN
                    RAISE EXCEPTION USING ERRCODE = '{{sqlState}}', MESSAGE = 'forced commit failure';
                END IF;
                RETURN NEW;
            END $$;
            CREATE CONSTRAINT TRIGGER fail_at_commit AFTER INSERT ON marca
            DEFERRABLE INITIALLY DEFERRED FOR EACH ROW EXECUTE FUNCTION fail_at_commit();
            """;
        return db.Database.ExecuteSqlRawAsync(sql);
    }

    [PostgresFact]
    public async Task Concurrent_repeated_payment_moves_stock_and_records_transition_once()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        var id = await CreateSale(client, connection);
        var responses = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => SaleState(client, id, "PAGADO")));
        foreach (var response in responses)
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        Assert.Equal(8, await Stock(connection));
        await using var db = postgres.Context(connection);
        Assert.Equal(1, await db.Logs.CountAsync(l => l.VentaID == id && l.Accion == "Cambio de estado de Venta"));
    }

    [PostgresFact]
    public async Task Promotion_association_batch_rolls_back_reactivation_on_a_later_foreign_key_failure()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        await using (var db = postgres.Context(connection))
        {
            (await db.ProductosPromocion.SingleAsync()).Activo = false;
            await db.SaveChangesAsync();
        }
        using var response = await client.PostAsJsonAsync("/api/ProductoPromocion", new[]
        {
            new ProductoPromocionPostDTO { ProductoID = 1, PromocionID = 1 },
            new ProductoPromocionPostDTO { ProductoID = 2, PromocionID = 999 }
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await using var verify = postgres.Context(connection);
        Assert.False((await verify.ProductosPromocion.SingleAsync()).Activo);
    }

    [PostgresFact]
    public async Task A_failure_after_header_insert_rolls_back_header_details_and_log()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        await using (var db = postgres.Context(connection))
        {
            await db.Database.ExecuteSqlRawAsync("CREATE FUNCTION reject_log() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test failure'; END $$; CREATE TRIGGER reject_log BEFORE INSERT ON log FOR EACH ROW EXECUTE FUNCTION reject_log();");
        }
        Assert.False((await client.PostAsJsonAsync("/api/Ventas", Sale())).IsSuccessStatusCode);
        await using var verify = postgres.Context(connection);
        Assert.Equal(0, await verify.Ventas.CountAsync());
        Assert.Equal(0, await verify.DetallesVenta.CountAsync());
    }

    [PostgresFact]
    public async Task Transfer_stock_is_conserved_and_only_destination_receives_once()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var source = await Login(factory);
        using var destination = await Login(factory, 3);
        using var outsider = await Login(factory, 4);
        Assert.Equal(HttpStatusCode.OK, (await source.PostAsJsonAsync("/api/Traslados", new TrasladoDTO
        {
            SucursalOrigenID = 1,
            SucursalDestinoID = 2,
            UsuarioID = 999,
            Detalles = [new() { ProductoID = 1, Cantidad = 2 }]
        })).StatusCode);
        int id;
        await using (var db = postgres.Context(connection))
        {
            var t = await db.Traslados.SingleAsync();
            id = t.TrasladoID;
            Assert.Equal(2, t.UsuarioID);
        }
        var details = await source.GetFromJsonAsync<JsonElement>($"/api/DetallesTraslado/{id}");
        Assert.Equal(1, details[0].GetProperty("productoID").GetInt32());
        Assert.Equal("Product 1", details[0].GetProperty("nombreProducto").GetString());
        Assert.Equal(2, details[0].GetProperty("cantidad").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync($"/api/Traslados/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await destination.PatchAsJsonAsync($"/api/Traslados/{id}/estado", "ENVIADO")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await destination.PutAsJsonAsync($"/api/Traslados/{id}", new
        {
            estado = "RECIBIDO"
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await source.PutAsJsonAsync($"/api/Traslados/{id}", new
        {
            estado = "ENVIADO"
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await source.PatchAsJsonAsync($"/api/Traslados/{id}/estado", "ENVIADO")).StatusCode);
        Assert.Equal(8, await Stock(connection));
        Assert.Equal(0, await Stock(connection, 2));
        Assert.Equal(HttpStatusCode.Forbidden, (await source.PatchAsJsonAsync($"/api/Traslados/{id}/estado", "RECIBIDO")).StatusCode);
        var receipt = new TrasladoPutDTO { Estado = "RECIBIDO", SucursalID = 3 };
        Assert.Equal(HttpStatusCode.OK, (await destination.PutAsJsonAsync($"/api/Traslados/{id}", receipt)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await destination.PutAsJsonAsync($"/api/Traslados/{id}", receipt)).StatusCode);
        Assert.Equal(8, await Stock(connection));
        Assert.Equal(2, await Stock(connection, 2));
        Assert.Equal(7, await Stock(connection, 3));
        Assert.Equal(HttpStatusCode.BadRequest, (await source.PatchAsJsonAsync($"/api/Traslados/{id}/estado", "ANULADO")).StatusCode);
    }

    [PostgresFact]
    public async Task Transfer_cancellation_restores_sent_stock_once_and_is_restricted_to_source_or_admin()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var source = await Login(factory);
        using var destination = await Login(factory, 3);
        using var admin = await Login(factory, 1);
        foreach (var send in new[] { false, true })
            foreach (var actor in new[] { source, admin })
            {
                Assert.Equal(HttpStatusCode.OK, (await source.PostAsJsonAsync("/api/Traslados", new TrasladoDTO
                {
                    SucursalOrigenID = 1,
                    SucursalDestinoID = 2,
                    Detalles = [new() { ProductoID = 1, Cantidad = 2 }]
                })).StatusCode);
                int id;
                await using (var db = postgres.Context(connection))
                    id = await db.Traslados.MaxAsync(t => t.TrasladoID);
                if (send)
                    Assert.Equal(HttpStatusCode.OK, (await source.PutAsJsonAsync($"/api/Traslados/{id}", new
                    {
                        estado = "ENVIADO"
                    })).StatusCode);
                Assert.Equal(send ? 8 : 10, await Stock(connection));
                Assert.Equal(HttpStatusCode.Forbidden, (await destination.PutAsJsonAsync($"/api/Traslados/{id}", new
                {
                    estado = "ANULADO"
                })).StatusCode);
                for (var repeat = 0; repeat < 2; repeat++)
                    Assert.Equal(HttpStatusCode.OK, (await actor.PutAsJsonAsync($"/api/Traslados/{id}", new
                    {
                        estado = "ANULADO"
                    })).StatusCode);
                Assert.Equal(10, await Stock(connection));
                Assert.Equal(0, await Stock(connection, 2));
                Assert.Equal(HttpStatusCode.BadRequest, (await source.PutAsJsonAsync($"/api/Traslados/{id}", new
                {
                    estado = "ENVIADO"
                })).StatusCode);
                Assert.Equal(HttpStatusCode.BadRequest, (await destination.PutAsJsonAsync($"/api/Traslados/{id}", new
                {
                    estado = "RECIBIDO"
                })).StatusCode);
            }
        var canceled = await source.GetFromJsonAsync<JsonElement>("/api/Traslados?sucursalIDSolicitante=1&filtro=anulado");
        Assert.Equal(4, canceled.GetProperty("totalCount").GetInt32());
    }

    [PostgresFact]
    public async Task Transfer_admin_can_manage_other_branches_and_failed_send_preserves_stock_and_state()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var admin = await Login(factory, 1);
        using var source = await Login(factory, 4);
        using var destination = await Login(factory, 3);
        Assert.Equal(HttpStatusCode.Forbidden, (await destination.PostAsJsonAsync("/api/Traslados", new TrasladoDTO
        {
            SucursalOrigenID = 3,
            SucursalDestinoID = 2,
            Detalles = [new() { ProductoID = 1, Cantidad = 3 }]
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/Traslados", new TrasladoDTO
        {
            SucursalOrigenID = 3,
            SucursalDestinoID = 2,
            Detalles = [new() { ProductoID = 1, Cantidad = 8 }]
        })).StatusCode);
        int id;
        await using (var db = postgres.Context(connection))
            id = await db.Traslados.Select(t => t.TrasladoID).SingleAsync();
        Assert.Equal(HttpStatusCode.BadRequest, (await source.PutAsJsonAsync($"/api/Traslados/{id}", new
        {
            estado = "ENVIADO"
        })).StatusCode);
        Assert.Equal(7, await Stock(connection, 3));
        Assert.Equal(0, await Stock(connection, 2));
        var transfer = await admin.GetFromJsonAsync<JsonElement>($"/api/Traslados/{id}");
        Assert.Equal("SOLICITADO", transfer.GetProperty("estado").GetString());
        Assert.Equal(JsonValueKind.Null, transfer.GetProperty("fechaEnvio").ValueKind);
        await admin.PutAsJsonAsync($"/api/Traslados/{id}", new
        {
            estado = "ANULADO"
        });
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/Traslados", new TrasladoDTO
        {
            SucursalOrigenID = 3,
            SucursalDestinoID = 2,
            Detalles = [new() { ProductoID = 1, Cantidad = 3 }]
        })).StatusCode);
        await using (var db = postgres.Context(connection))
            id = await db.Traslados.MaxAsync(t => t.TrasladoID);
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync($"/api/Traslados/{id}", new
        {
            estado = "ENVIADO"
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync($"/api/Traslados/{id}", new
        {
            estado = "RECIBIDO"
        })).StatusCode);
        Assert.Equal(4, await Stock(connection, 3));
        Assert.Equal(3, await Stock(connection, 2));
    }

    [PostgresFact]
    public async Task Promotions_respect_dates_and_never_produce_negative_prices()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        await using (var db = postgres.Context(connection))
        {
            var p = await db.Promociones.SingleAsync();
            p.FechaFin = DateTime.UtcNow.AddDays(-2);
            await db.SaveChangesAsync();
        }
        await CreateSale(client, connection);
        await using (var db = postgres.Context(connection))
            Assert.Equal(200m, (await db.Ventas.SingleAsync()).Total);
        var product = new Producto { PrecioUnitario = 100m };
        Assert.Equal(0m, PromotionPricing.Price(product.PrecioUnitario, new Promocion { TipoDescuento = "FIJO", ValorDescuento = 200 }));
        Assert.Throws<ArgumentException>(() => PromotionPricing.Validate("PORCENTAJE", 101, DateTime.UtcNow, DateTime.UtcNow.AddDays(1)));
        Assert.Throws<ArgumentException>(() => PromotionPricing.Validate("OTHER", 1, DateTime.UtcNow, DateTime.UtcNow.AddDays(1)));
    }

    [PostgresFact]
    public async Task Backup_runs_real_pg_dump_and_produces_a_restorable_archive()
    {
        var connection = await Seed();
        var storage = new InspectBackup(postgres);
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = connection,
            ["Backup:PgDumpPath"] = PostgresFixture.Tool("pg_dump")
        }).Build();
        await new BackupService(new Data.Backups.PostgresBackupExporter(config), storage, true, new BackupExecutionLock()).GenerarBackupAsync();
        Assert.True(storage.Inspected);
        Assert.False(File.Exists(storage.Path));
        var exporter = new Data.Backups.PostgresBackupExporter(config);
        string? failedPath = null;
        await Assert.ThrowsAsync<IOException>(() => exporter.ExportAsync((path, _) =>
        {
            failedPath = path;
            throw new IOException("simulated storage failure");
        }));
        Assert.NotNull(failedPath);
        Assert.False(Directory.Exists(Path.GetDirectoryName(failedPath)));
        using var cancelledUpload = new CancellationTokenSource();
        string? cancelledPath = null;
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => exporter.ExportAsync(async (path, token) =>
        {
            cancelledPath = path;
            cancelledUpload.Cancel();
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
        }, cancelledUpload.Token));
        Assert.NotNull(cancelledPath);
        Assert.False(Directory.Exists(Path.GetDirectoryName(cancelledPath)));
        var invalid = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = connection,
            ["Backup:PgDumpPath"] = "missing_pg_dump_executable"
        }).Build();
        await Assert.ThrowsAsync<InvalidOperationException>(() => new BackupService(new Data.Backups.PostgresBackupExporter(invalid), storage, true, new BackupExecutionLock()).GenerarBackupAsync());
    }
    [PostgresFact]
    public async Task Catalogue_reactivation_duplicates_and_pagination_behave_consistently()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        using var admin = await Login(factory, 1);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/Categorias", "Other")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await client.PutAsJsonAsync("/api/Categorias/1", "Other")).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            (await db.Marcas.SingleAsync()).Activo = false;
            (await db.Categorias.SingleAsync(c => c.CategoriaProductoID == 1)).Activo = false;
            await db.SaveChangesAsync();
        }
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/Marcas", new MarcaAlterDTO { Nombre = "Brand", ImagenUrl = "test" })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsJsonAsync("/api/Categorias", "Category")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/Marcas/paginados?pageSize=0")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/Marcas/paginados?pageSize=101")).StatusCode);
        var categories = await client.GetFromJsonAsync<JsonElement>("/api/Categorias");
        Assert.Equal(2, categories.GetArrayLength());
        var branches = await client.GetFromJsonAsync<JsonElement>("/api/Sucursales?pageSize=1&pageNumber=2");
        Assert.Single(branches.GetProperty("items").EnumerateArray());
        Assert.Equal(3, branches.GetProperty("totalCount").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PutAsJsonAsync("/api/Usuarios/2", new UsuarioAlterDTO
        {
            Nombre = "Different person",
            NombreUsuario = "user3",
            Email = "different@example.test",
            RolID = 2
        })).StatusCode);
    }

    [PostgresFact]
    public async Task Reports_only_count_paid_sales_in_the_requested_year_and_history_keeps_applied_price()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var client = await Login(factory);
        await CreateSale(client, connection, Sale(50));
        var paid = await CreateSale(client, connection);
        await SaleState(client, paid, "PAGADO");
        var canceled = await CreateSale(client, connection, Sale(3));
        await SaleState(client, canceled, "PAGADO");
        await SaleState(client, canceled, "CANCELADO");
        var previousYear = await CreateSale(client, connection, Sale(1));
        await SaleState(client, previousYear, "PAGADO");
        await using (var db = postgres.Context(connection))
        {
            (await db.Ventas.FindAsync(paid))!.Fecha = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            (await db.Ventas.FindAsync(previousYear))!.Fecha = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            (await db.Promociones.SingleAsync()).ValorDescuento = 90;
            await db.SaveChangesAsync();
        }
        var report = await client.GetFromJsonAsync<JsonElement>("/api/Productos/reporte-mensual?anio=2026&mes=1");
        Assert.Equal(2, report.EnumerateArray().Sum(p => p.GetProperty("cantidadVendida").GetInt32()));
        var top = await client.GetFromJsonAsync<JsonElement>("/api/Productos/top-vendidos");
        Assert.Equal(3, top.EnumerateArray().Sum(p => p.GetProperty("cantidadVendida").GetInt32()));
        var history = await client.GetFromJsonAsync<JsonElement>($"/api/DetallesVenta/{paid}");
        Assert.Equal(90m, history[0].GetProperty("promocion").GetProperty("precioFinal").GetDecimal());
        Assert.Equal(10m, history[0].GetProperty("promocion").GetProperty("valorDescuento").GetDecimal());
    }

    [PostgresFact]
    public async Task Carrito_and_cotizacion_repository_updates_persist_details()
    {
        var connection = await Seed();
        await using var db = postgres.Context(connection);
        var carts = new Data.Repositories.Implementations.Carritos.CarritoRepository(db);
        var cart = new Entities.Carrito.Carrito
        {
            ClienteID = 1,
            FechaCreacion = DateTime.UtcNow,
            Total = 100,
            Detalles = [new() { ProductoID = 1, Cantidad = 1, PrecioUnitario = 100, Subtotal = 100 }]
        };
        await carts.AgregarAsync(cart);
        await carts.ActualizarAsync(new Entities.Carrito.Carrito
        {
            CarritoID = cart.CarritoID,
            Total = 200,
            Detalles = [new() { ProductoID = 1, Cantidad = 2, PrecioUnitario = 100, Subtotal = 200 }]
        });
        db.ChangeTracker.Clear();
        Assert.Equal(2, (await carts.ObtenerPorCliente(1))!.Detalles.Single().Cantidad);
        var quotes = new Data.Repositories.Implementations.Cotizaciones.CotizacionRepository(db);
        var quote = new Entities.Cotizaciones.Cotizacion
        {
            ClienteID = 1,
            SucursalID = 1,
            Fecha = DateTime.UtcNow,
            Estado = "BORRADOR",
            TotalEstimado = 100,
            Detalles = [new() { ProductoID = 1, Cantidad = 1, PrecioUnitario = 100, Subtotal = 100 }]
        };
        await quotes.AgregarAsync(quote);
        await quotes.ActualizarAsync(new Entities.Cotizaciones.Cotizacion
        {
            CotizacionID = quote.CotizacionID,
            Fecha = quote.Fecha,
            Estado = "BORRADOR",
            TotalEstimado = 300,
            Detalles = [new() { ProductoID = 1, Cantidad = 3, PrecioUnitario = 100, Subtotal = 300 }]
        });
        db.ChangeTracker.Clear();
        Assert.Equal(3, (await quotes.ObtenerPorIdAsync(quote.CotizacionID))!.Detalles.Single().Cantidad);
    }

    private static async Task<HttpClient> LoginCustomer(CommerceApiFactory factory, string username = "client")
    {
        var client = factory.CreateClient(new()
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });
        using var response = await client.PostAsJsonAsync("/api/Clientes/login", new LoginDTO
        {
            NombreUsuario = username,
            Contrasena = SecurityApiFactory.Password
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        client.DefaultRequestHeaders.Authorization = new("Bearer", body.GetProperty("token").GetString());
        return client;
    }

    private static CotizacionPostDTO Quote(int branch = 1) => new()
    {
        SucursalID = branch,
        Detalles = [new() { ProductoID = 1, Cantidad = 2 }]
    };

    private static async Task<CotizacionGetDTO> CreateQuote(HttpClient client, CotizacionPostDTO? request = null)
    {
        using var response = await client.PostAsJsonAsync("/api/Cotizaciones", request ?? Quote());
        Assert.True(response.StatusCode == HttpStatusCode.Created, await response.Content.ReadAsStringAsync());
        Assert.NotNull(response.Headers.Location);
        return (await response.Content.ReadFromJsonAsync<CotizacionGetDTO>())!;
    }

    private static Task<HttpResponseMessage> QuoteState(HttpClient client, int id, string state) =>
        client.PatchAsJsonAsync($"/api/Cotizaciones/{id}/estado", new CotizacionEstadoDTO { Estado = state });

    [PostgresFact]
    public async Task Cart_is_private_recalculates_prices_and_invalid_batches_are_atomic()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await LoginCustomer(factory);
        using var employee = await Login(factory);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.GetAsync("/api/Carritos/actual")).StatusCode);
        var empty = await customer.GetFromJsonAsync<CarritoGetDTO>("/api/Carritos/actual");
        Assert.Null(empty!.CarritoID);
        Assert.Empty(empty.Detalles);
        using var put = await customer.PutAsJsonAsync("/api/Carritos/actual", new
        {
            clienteID = 999,
            total = 0.01m,
            detalles = new[] { new { productoID = 1, cantidad = 2, precioUnitario = 0.01m, subtotal = 0.01m } }
        });
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var cart = (await put.Content.ReadFromJsonAsync<CarritoGetDTO>())!;
        Assert.Equal(1, cart.ClienteID);
        Assert.Equal(180m, cart.Total);
        Assert.Equal(90m, cart.Detalles.Single().PrecioUnitario);
        foreach (var lines in new[]
        {
            new[] { new ProductoCantidadDTO { ProductoID = 1, Cantidad = 0 } },
            new[] { new ProductoCantidadDTO { ProductoID = 1, Cantidad = 1 }, new ProductoCantidadDTO { ProductoID = 1, Cantidad = 2 } }
        })
            Assert.Equal(HttpStatusCode.BadRequest, (await customer.PutAsJsonAsync("/api/Carritos/actual", new
            {
                detalles = lines
            })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await customer.PutAsJsonAsync("/api/Carritos/actual", new
        {
            detalles = new[] { new { productoID = 1, cantidad = 3 }, new { productoID = 999, cantidad = 1 } }
        })).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await customer.PutAsJsonAsync("/api/Carritos/actual", new
        {
            detalles = (object?)null
        })).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            var persisted = await db.Carritos.Include(c => c.Detalles).SingleAsync();
            Assert.Equal(180m, persisted.Total);
            Assert.Equal(2, persisted.Detalles.Single().Cantidad);
            (await db.Productos.FindAsync(1))!.PrecioUnitario = 120;
            await db.SaveChangesAsync();
        }
        Assert.Equal(216m, (await customer.GetFromJsonAsync<CarritoGetDTO>("/api/Carritos/actual"))!.Total);
        Assert.Equal(10, await Stock(connection));
    }

    [PostgresFact]
    public async Task Concurrent_cart_creation_has_one_owner_cart_and_inactive_products_can_be_removed()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await LoginCustomer(factory);
        var responses = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => customer.PutAsJsonAsync(
            "/api/Carritos/actual/productos/1", new CarritoCantidadDTO { Cantidad = 2 })));
        foreach (var response in responses)
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        await using (var db = postgres.Context(connection))
        {
            Assert.Equal(1, await db.Carritos.CountAsync());
            var cart = await db.Carritos.Include(c => c.Detalles).SingleAsync();
            Assert.Single(cart.Detalles);
            Assert.Equal(2, cart.Detalles.Single().Cantidad);
            (await db.Productos.FindAsync(1))!.Activo = false;
            await db.SaveChangesAsync();
        }
        Assert.False((await customer.GetFromJsonAsync<CarritoGetDTO>("/api/Carritos/actual"))!.Detalles.Single().ProductoActivo);
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PutAsJsonAsync("/api/Carritos/actual/productos/1", new
        {
            cantidad = 3
        })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await customer.DeleteAsync("/api/Carritos/actual/productos/1")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await customer.DeleteAsync("/api/Carritos/actual/productos/1")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await customer.PutAsJsonAsync("/api/Carritos/actual/productos/2", new
        {
            cantidad = 1
        })).StatusCode);
        for (var i = 0; i < 2; i++)
            Assert.Equal(HttpStatusCode.NoContent, (await customer.DeleteAsync("/api/Carritos/actual")).StatusCode);
        Assert.Empty((await customer.GetFromJsonAsync<CarritoGetDTO>("/api/Carritos/actual"))!.Detalles);
        Assert.Equal(10, await Stock(connection));
    }

    [PostgresFact]
    public async Task Quotes_from_cart_keep_cart_and_stock_and_report_branch_availability()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await LoginCustomer(factory);
        using var employee = await Login(factory);
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PostAsJsonAsync("/api/Cotizaciones/desde-carrito", new
        {
            sucursalID = 2
        })).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await customer.PutAsJsonAsync("/api/Carritos/actual/productos/1", new
        {
            cantidad = 2
        })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.PostAsJsonAsync("/api/Cotizaciones/desde-carrito", new
        {
            sucursalID = 1
        })).StatusCode);
        using var response = await customer.PostAsJsonAsync("/api/Cotizaciones/desde-carrito", new
        {
            sucursalID = 2,
            clienteID = 999,
            totalEstimado = 1
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var quote = (await response.Content.ReadFromJsonAsync<CotizacionGetDTO>())!;
        Assert.Equal("BORRADOR", quote.Estado);
        Assert.Equal(1, quote.ClienteID);
        Assert.Equal(180m, quote.TotalEstimado);
        Assert.False(quote.Detalles.Single().ExistenciaDisponible);
        Assert.Single((await customer.GetFromJsonAsync<CarritoGetDTO>("/api/Carritos/actual"))!.Detalles);
        Assert.Equal(10, await Stock(connection));
        Assert.Equal(0, await Stock(connection, 2));
        Assert.Equal(HttpStatusCode.BadRequest, (await customer.PostAsJsonAsync("/api/Cotizaciones", Quote(999))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await customer.PostAsJsonAsync("/api/Cotizaciones", new CotizacionPostDTO { SucursalID = 1 })).StatusCode);
    }

    [PostgresFact]
    public async Task Quote_scope_is_enforced_for_customers_branches_and_paged_lists()
    {
        var connection = await Seed();
        await using (var db = postgres.Context(connection))
        {
            db.Clientes.Add(new Cliente { NombreUsuario = "other", Nombre = "Other", Contrasena = Hash, Activo = true, FechaRegistro = DateTime.UtcNow });
            await db.SaveChangesAsync();
        }
        using var factory = new CommerceApiFactory(connection);
        using var customer = await LoginCustomer(factory);
        using var other = await LoginCustomer(factory, "other");
        using var employee = await Login(factory);
        using var outsider = await Login(factory, 3);
        using var admin = await Login(factory, 1);
        var quote = await CreateQuote(customer);
        var id = quote.CotizacionID;
        var otherQuote = await CreateQuote(other, Quote(2));
        Assert.Equal(HttpStatusCode.Forbidden, (await other.GetAsync($"/api/Cotizaciones/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await outsider.GetAsync($"/api/Cotizaciones/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync($"/api/Cotizaciones/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await other.PutAsJsonAsync($"/api/Cotizaciones/{id}", new CotizacionPutDTO { Detalles = Quote().Detalles })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await QuoteState(other, id, "ANULADA")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await QuoteState(outsider, id, "EMITIDA")).StatusCode);
        var forged = Quote();
        forged.ClienteID = otherQuote.ClienteID;
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.PostAsJsonAsync("/api/Cotizaciones", forged)).StatusCode);
        var crossBranch = Quote(2);
        crossBranch.ClienteID = 1;
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.PostAsJsonAsync("/api/Cotizaciones", crossBranch)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await employee.PostAsJsonAsync("/api/Cotizaciones", Quote())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync($"/api/Cotizaciones?clienteId={otherQuote.ClienteID}")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await employee.GetAsync("/api/Cotizaciones?sucursalId=2")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await customer.GetAsync("/api/Cotizaciones?pageSize=101")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await customer.GetAsync("/api/Cotizaciones?estado=INVALIDO")).StatusCode);
        foreach (var scoped in new[] { customer, other, employee, outsider })
        {
            var page = await scoped.GetFromJsonAsync<JsonElement>("/api/Cotizaciones?pageSize=1");
            Assert.Equal(1, page.GetProperty("totalCount").GetInt32());
        }
        Assert.Equal(2, (await admin.GetFromJsonAsync<JsonElement>("/api/Cotizaciones?pageSize=1")).GetProperty("totalCount").GetInt32());
        Assert.Null((await other.GetFromJsonAsync<CarritoGetDTO>("/api/Carritos/actual"))!.CarritoID);
    }

    [PostgresFact]
    public async Task Quote_issue_refreshes_prices_and_terminal_states_keep_prices_without_stock_effects()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var customer = await LoginCustomer(factory);
        using var employee = await Login(factory);
        var quote = await CreateQuote(customer);
        var id = quote.CotizacionID;
        Assert.Equal(HttpStatusCode.Forbidden, (await QuoteState(customer, id, "EMITIDA")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await QuoteState(customer, id, "ACEPTADA")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await customer.PutAsJsonAsync($"/api/Cotizaciones/{id}", new CotizacionPutDTO
        {
            Detalles = [new() { ProductoID = 1, Cantidad = 3 }]
        })).StatusCode);
        await using (var db = postgres.Context(connection))
        {
            (await db.Productos.FindAsync(1))!.PrecioUnitario = 120;
            await db.SaveChangesAsync();
        }
        using var issued = await QuoteState(employee, id, "emitida");
        Assert.Equal(HttpStatusCode.OK, issued.StatusCode);
        Assert.Equal(324m, (await issued.Content.ReadFromJsonAsync<CotizacionGetDTO>())!.TotalEstimado);
        await using (var db = postgres.Context(connection))
        {
            (await db.Productos.FindAsync(1))!.PrecioUnitario = 200;
            await db.SaveChangesAsync();
        }
        Assert.Equal(HttpStatusCode.OK, (await QuoteState(employee, id, "EMITIDA")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await customer.PutAsJsonAsync($"/api/Cotizaciones/{id}", new CotizacionPutDTO { Detalles = Quote().Detalles })).StatusCode);
        var accepted = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => QuoteState(customer, id, "ACEPTADA")));
        foreach (var response in accepted)
            Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.Conflict, (await QuoteState(employee, id, "BORRADOR")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await QuoteState(customer, id, "RECHAZADA")).StatusCode);
        var persisted = (await customer.GetFromJsonAsync<CotizacionGetDTO>($"/api/Cotizaciones/{id}"))!;
        Assert.Equal("ACEPTADA", persisted.Estado);
        Assert.Equal(324m, persisted.TotalEstimado);
        var canceled = await CreateQuote(customer);
        Assert.Equal(HttpStatusCode.OK, (await QuoteState(customer, canceled.CotizacionID, "ANULADA")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await QuoteState(customer, canceled.CotizacionID, "ANULADA")).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await QuoteState(employee, canceled.CotizacionID, "EMITIDA")).StatusCode);
        var rejected = await CreateQuote(customer);
        Assert.Equal(HttpStatusCode.OK, (await QuoteState(employee, rejected.CotizacionID, "EMITIDA")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await QuoteState(customer, rejected.CotizacionID, "RECHAZADA")).StatusCode);
        Assert.Equal(10, await Stock(connection));
        await using var verify = postgres.Context(connection);
        Assert.Equal(0, await verify.Ventas.CountAsync());
        Assert.Equal(1, await verify.Logs.CountAsync(l => l.Observacion == $"Cotización {id}; estado EMITIDA."));
    }

    [PostgresFact]
    public async Task Quote_log_failure_rolls_back_header_and_lines()
    {
        var connection = await Seed();
        using var factory = new CommerceApiFactory(connection);
        using var employee = await Login(factory);
        await using (var db = postgres.Context(connection))
            await db.Database.ExecuteSqlRawAsync("CREATE FUNCTION reject_log() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test failure'; END $$; CREATE TRIGGER reject_log BEFORE INSERT ON log FOR EACH ROW EXECUTE FUNCTION reject_log();");
        var request = Quote();
        request.ClienteID = 1;
        Assert.False((await employee.PostAsJsonAsync("/api/Cotizaciones", request)).IsSuccessStatusCode);
        await using var verify = postgres.Context(connection);
        Assert.Equal(0, await verify.Cotizaciones.CountAsync());
        Assert.Equal(0, await verify.Set<Entities.Cotizaciones.DetalleCotizacion>().CountAsync());
        Assert.Equal(10, await Stock(connection));
    }

    private sealed class InspectBackup(PostgresFixture postgres) : IBackupStorage
    {
        public bool Inspected; public string? Path;
        public async Task UploadAsync(string path, CancellationToken token)
        {
            Path = path;
            var listing = PostgresFixture.Run(PostgresFixture.Tool("pg_restore"), "--list", path);
            Assert.Contains("producto", listing);
            Assert.Contains("inventario", listing);
            var target = new Npgsql.NpgsqlConnectionStringBuilder(postgres.NewConnection());
            var admin = new Npgsql.NpgsqlConnectionStringBuilder(target.ConnectionString) { Database = "postgres" };
            await using (var connection = new Npgsql.NpgsqlConnection(admin.ConnectionString))
            {
                await connection.OpenAsync(token);
                await using var command = new Npgsql.NpgsqlCommand($"CREATE DATABASE \"{target.Database}\"", connection);
                await command.ExecuteNonQueryAsync(token);
            }
            PostgresFixture.Run(PostgresFixture.Tool("pg_restore"), "-h", "127.0.0.1", "-p", postgres.Port.ToString(), "-U", "storeonline_test", "-d", target.Database!, "--no-owner", path);
            await using var restored = postgres.Context(target.ConnectionString);
            Assert.Equal(2, await restored.Productos.CountAsync(token));
            Inspected = true;
        }
    }
}