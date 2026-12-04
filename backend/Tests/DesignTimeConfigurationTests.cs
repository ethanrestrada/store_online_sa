using System.Text.Json;
using API;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace StoreOnline.Tests;

[CollectionDefinition("Design-time configuration", DisableParallelization = true)]
public sealed class DesignTimeConfigurationCollection
{
}

[Collection("Design-time configuration")]
public sealed class DesignTimeConfigurationTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "storeonline-config-tests-" + Guid.NewGuid().ToString("N"));
    private readonly Dictionary<string, string?> originalEnvironment = new();
    private const string BaseConnection = "Host=localhost;Database=base;Username=test";
    private const string DevelopmentConnection = "Host=localhost;Database=development;Username=test";

    public DesignTimeConfigurationTests()
    {
        Directory.CreateDirectory(directory);
        foreach (var key in new[] { "ConnectionStrings__DefaultConnection", "DOTNET_ENVIRONMENT", "ASPNETCORE_ENVIRONMENT" })
        {
            originalEnvironment[key] = Environment.GetEnvironmentVariable(key);
            Environment.SetEnvironmentVariable(key, null);
        }
    }

    private void WriteConfiguration(string environment, string connection) => File.WriteAllText(
        Path.Combine(directory, environment.Length == 0 ? "appsettings.json" : $"appsettings.{environment}.json"),
        JsonSerializer.Serialize(new
        {
            ConnectionStrings = new
            {
                DefaultConnection = connection
            }
        }));

    private Data.AppDbContext Create(params string[] args) => new AppDbContextFactory()
        .CreateDbContext(["--content-root", directory, .. args]);

    [Fact]
    public void Development_file_is_loaded_by_default_and_overrides_base_configuration()
    {
        WriteConfiguration("", BaseConnection);
        WriteConfiguration("Development", DevelopmentConnection);
        using var context = Create();
        Assert.Equal(DevelopmentConnection, context.Database.GetConnectionString());
    }

    [Fact]
    public void Base_configuration_is_used_when_the_environment_file_is_absent()
    {
        WriteConfiguration("", BaseConnection);
        using var context = Create();
        Assert.Equal(BaseConnection, context.Database.GetConnectionString());
    }

    [Theory]
    [InlineData("DOTNET_ENVIRONMENT")]
    [InlineData("ASPNETCORE_ENVIRONMENT")]
    public void Selected_environment_loads_its_own_configuration(string variable)
    {
        WriteConfiguration("Development", DevelopmentConnection);
        WriteConfiguration("Production", BaseConnection);
        Environment.SetEnvironmentVariable(variable, "Production");
        using var context = Create();
        Assert.Equal(BaseConnection, context.Database.GetConnectionString());
    }

    [Fact]
    public void Command_line_environment_overrides_environment_variables()
    {
        WriteConfiguration("Development", DevelopmentConnection);
        WriteConfiguration("Production", BaseConnection);
        Environment.SetEnvironmentVariable("DOTNET_ENVIRONMENT", "Production");
        using var context = Create("--environment", "Development");
        Assert.Equal(DevelopmentConnection, context.Database.GetConnectionString());
    }

    [Fact]
    public void Connection_environment_variable_overrides_json_and_command_line_overrides_both()
    {
        WriteConfiguration("Development", DevelopmentConnection);
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", BaseConnection);
        using var fromEnvironment = Create();
        Assert.Equal(BaseConnection, fromEnvironment.Database.GetConnectionString());
        const string commandLineConnection = "Host=localhost;Database=command_line;Username=test";
        using var fromArguments = Create("--ConnectionStrings:DefaultConnection", commandLineConnection);
        Assert.Equal(commandLineConnection, fromArguments.Database.GetConnectionString());
    }

    [Fact]
    public void Missing_connection_fails_with_configuration_guidance_instead_of_a_fake_database()
    {
        var error = Assert.Throws<InvalidOperationException>(() => Create());
        Assert.Contains("API/appsettings.Development.json", error.Message);
        Assert.DoesNotContain("storeonline_design_only", error.Message);
    }

    public void Dispose()
    {
        foreach (var pair in originalEnvironment)
            Environment.SetEnvironmentVariable(pair.Key, pair.Value);
        Directory.Delete(directory, recursive: true);
    }
}