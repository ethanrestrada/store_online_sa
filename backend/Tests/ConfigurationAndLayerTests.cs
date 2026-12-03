using API;
using Business.Services.Ventas;
using Common.DTOs;
using Data;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace StoreOnline.Tests;

public sealed class ConfigurationAndLayerTests
{
    [Theory]
    [InlineData(-1, 1, true)]
    [InlineData(1, 2, false)]
    [InlineData(-2, -1, false)]
    public void Promotions_respect_the_exact_start_and_end_times(int startHours, int endHours, bool expected)
    {
        var now = new DateTime(2026, 12, 3, 12, 0, 0, DateTimeKind.Utc);
        var product = new Entities.Productos.Producto
        {
            PromocionProductos = [new() { Activo = true, Promocion = new()
            { Activo = true, TipoDescuento = "PORCENTAJE", ValorDescuento = 10, FechaInicio = now.AddHours(startHours), FechaFin = now.AddHours(endHours) } }]
        };
        Assert.Equal(expected, Common.Utils.PromotionPricing.Select(product, now) is not null);
    }

    [Fact]
    public void Business_and_contracts_do_not_reference_database_or_storage_sdks()
    {
        foreach (var assembly in new[] { typeof(CommerceOperations).Assembly, typeof(VentaDTO).Assembly })
            Assert.DoesNotContain(assembly.GetReferencedAssemblies(), reference =>
                reference.Name!.StartsWith("Microsoft.EntityFrameworkCore") ||
                reference.Name.StartsWith("Npgsql") || reference.Name.StartsWith("Supabase"));
        Assert.DoesNotContain(typeof(AppDbContext).Assembly.GetReferencedAssemblies(), reference => reference.Name == "Business");
    }

    [Theory]
    [InlineData("Jwt:Secret", "short")]
    [InlineData("Jwt:Issuer", "")]
    [InlineData("Jwt:Audience", "")]
    [InlineData("ConnectionStrings:DefaultConnection", "")]
    [InlineData("ConnectionStrings:DefaultConnection", "invalid-connection-secret-value")]
    [InlineData("Backup:Enabled", "yes")]
    [InlineData("Backup:Enabled", "true")]
    public void Invalid_required_configuration_is_rejected_without_exposing_values(string key, string value)
    {
        var values = new Dictionary<string, string?>
        {
            ["Jwt:Secret"] = "Test-only-configuration-key-with-at-least-32-bytes",
            ["Jwt:Issuer"] = "Tests",
            ["Jwt:Audience"] = "Tests",
            ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=test;Username=test",
            ["Backup:Enabled"] = "false"
        };
        values[key] = value;
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        var error = Assert.Throws<InvalidOperationException>(() => ConfigurationValidation.Validate(configuration));
        Assert.DoesNotContain("invalid-connection-secret-value", error.Message);
    }
}
