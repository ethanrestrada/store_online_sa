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
    private async Task<string> SeedReports()
    {
        var connection = await Seed();
        await using var db = postgres.Context(connection);
        db.Clientes.Add(new Cliente { ClienteID = 2, Nombre = "Historical client", NombreUsuario = "historical", Contrasena = Hash, Activo = false, FechaRegistro = DateTime.UtcNow });
        var rows = new[] {
            ("2026-01-01T00:00:00Z", 1, 1, 1, "PAGADO"),
            ("2026-01-31T23:59:59.999Z", 1, 1, 2, "PAGADO"),
            ("2026-01-10T12:00:00Z", 2, 2, 4, "PAGADO"),
            ("2026-02-01T00:00:00Z", 1, 2, 5, "PAGADO"),
            ("2025-12-31T23:59:59Z", 1, 1, 6, "PAGADO"),
            ("2026-01-15T12:00:00Z", 1, 2, 20, "PENDIENTE"),
            ("2026-01-16T12:00:00Z", 1, 2, 20, "ANULADO") };
        foreach (var (date, branch, customer, quantity, status) in rows)
            db.Ventas.Add(new Venta
            {
                Fecha = DateTime.Parse(date, null, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal),
                Serie = "REPORT-" + Guid.NewGuid().ToString("N"),
                SucursalID = branch,
                ClienteID = customer,
                UsuarioID = branch == 1 ? 2 : 3,
                Estado = status,
                Total = quantity * 100m,
                Detalles = [new() { ProductoID = 1, Cantidad = quantity, PrecioUnitario = 100, PrecioOriginal = 100, Subtotal = quantity * 100m, Activo = true }]
            });
        await db.SaveChangesAsync();
        return connection;
    }

    [PostgresFact]
    public async Task Customer_reports_include_only_paid_purchases_in_inclusive_UTC_dates_and_preserve_history()
    {
        var connection = await SeedReports();
        using var factory = new CommerceApiFactory(connection);
        using var admin = await Login(factory, 1);
        using var manager = await Login(factory);
        const string range = "fechaDesde=2026-01-01&fechaHasta=2026-01-31";
        var frequent = await admin.GetFromJsonAsync<JsonElement>("/api/reportes/clientes-frecuentes?" + range + "&pageSize=1");
        Assert.Equal(2, frequent.GetProperty("totalCount").GetInt32());
        var first = frequent.GetProperty("items")[0];
        Assert.Equal(1, first.GetProperty("clienteID").GetInt32());
        Assert.Equal(2, first.GetProperty("compras").GetInt32());
        Assert.Equal(300m, first.GetProperty("totalComprado").GetDecimal());
        var second = await admin.GetFromJsonAsync<JsonElement>("/api/reportes/clientes-frecuentes?" + range + "&pageSize=1&pageNumber=2");
        Assert.Equal("Historical client", second.GetProperty("items")[0].GetProperty("nombre").GetString());
        var purchases = await admin.GetFromJsonAsync<JsonElement>("/api/reportes/compras?" + range + "&pageSize=1");
        Assert.Equal(3, purchases.GetProperty("totalCount").GetInt32());
        Assert.Equal(200m, purchases.GetProperty("items")[0].GetProperty("total").GetDecimal());
        var scoped = await manager.GetFromJsonAsync<JsonElement>("/api/reportes/compras?" + range);
        Assert.Equal(2, scoped.GetProperty("totalCount").GetInt32());
        Assert.All(scoped.GetProperty("items").EnumerateArray(), row => Assert.Equal(1, row.GetProperty("sucursalID").GetInt32()));
        var byClient = await admin.GetFromJsonAsync<JsonElement>("/api/reportes/compras?fechaDesde=2026-01-31&fechaHasta=2026-02-01&clienteId=2");
        Assert.Equal(1, byClient.GetProperty("totalCount").GetInt32());
        Assert.Equal(500m, byClient.GetProperty("items")[0].GetProperty("total").GetDecimal());
        var empty = await admin.GetFromJsonAsync<JsonElement>("/api/reportes/compras?fechaDesde=2024-01-01&fechaHasta=2024-12-31");
        Assert.Equal(0, empty.GetProperty("totalCount").GetInt32());
    }

    [PostgresFact]
    public async Task Reports_enforce_roles_scope_required_dates_and_valid_pagination()
    {
        var connection = await SeedReports();
        using var factory = new CommerceApiFactory(connection);
        using var manager = await Login(factory);
        using var customer = await LoginCustomer(factory);
        foreach (var endpoint in new[] { "clientes-frecuentes", "compras" })
        {
            var url = "/api/reportes/" + endpoint + "?fechaDesde=2026-01-01&fechaHasta=2026-01-31";
            Assert.Equal(HttpStatusCode.Forbidden, (await customer.GetAsync(url)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await manager.GetAsync(url + "&sucursalId=2")).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await manager.GetAsync("/api/reportes/" + endpoint)).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await manager.GetAsync(url + "&pageSize=101")).StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, (await manager.GetAsync(url + "&pageNumber=0")).StatusCode);
        }
        foreach (var query in new[] { "fechaDesde=2026-02-01&fechaHasta=2026-01-01", "fechaDesde=bad&fechaHasta=2026-01-01",
            "fechaDesde=2026-01-01&fechaHasta=2026-01-31&clienteId=-1", "fechaDesde=2026-01-01&fechaHasta=2026-01-31&sucursalId=0" })
            Assert.Equal(HttpStatusCode.BadRequest, (await manager.GetAsync("/api/reportes/compras?" + query)).StatusCode);
        foreach (var report in new[] { "top-vendidos", "bajo-stock", "reporte-mensual" })
            Assert.Equal(HttpStatusCode.Forbidden, (await manager.GetAsync("/api/productos/" + report + "?sucursalId=2")).StatusCode);
    }

    [PostgresFact]
    public async Task Monthly_report_returns_numeric_month_and_year_for_chart_without_cross_year_or_branch_leaks()
    {
        var connection = await SeedReports();
        using var factory = new CommerceApiFactory(connection);
        using var admin = await Login(factory, 1);
        using var manager = await Login(factory);
        var rows = await admin.GetFromJsonAsync<List<ProductoVentasMensualesDTO>>("/api/productos/reporte-mensual?anio=2026");
        Assert.Equal(2, rows!.Count);
        Assert.All(rows, row => Assert.Equal(2026, row.Anio));
        Assert.Equal(7, rows.Single(row => row.NumeroMes == 1).CantidadVendida);
        Assert.Equal(5, rows.Single(row => row.NumeroMes == 2).CantidadVendida);
        var scoped = await manager.GetFromJsonAsync<List<ProductoVentasMensualesDTO>>("/api/productos/reporte-mensual?anio=2026&mes=1");
        Assert.Equal(3, Assert.Single(scoped!).CantidadVendida);
        var old = await admin.GetFromJsonAsync<List<ProductoVentasMensualesDTO>>("/api/productos/reporte-mensual?anio=2025");
        Assert.Equal(6, Assert.Single(old!).CantidadVendida);
    }
}