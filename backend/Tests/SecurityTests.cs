using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Common.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Xunit;

namespace StoreOnline.Tests;

public sealed class SecurityTests
{
    [Fact]
    public async Task Employee_profile_uses_token_identity_and_returns_current_data_without_password()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        foreach (var name in new[] { "employee", "admin" })
        {
            client.DefaultRequestHeaders.Authorization = new("Bearer", await Login(client, "Usuarios", name));
            var user = name == "employee" ? factory.Employee : factory.Admin;
            user.Nombre = "Updated " + name;
            using var response = await client.GetAsync("/api/usuarios/actual?userId=999");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.Equal(user.UsuarioID, body.GetProperty("usuarioID").GetInt32());
            Assert.Equal(user.Nombre, body.GetProperty("nombre").GetString());
            Assert.Equal(user.SucursalID, body.GetProperty("sucursal").GetProperty("sucursalID").GetInt32());
            Assert.False(body.TryGetProperty("contrasena", out _));
        }
        client.DefaultRequestHeaders.Authorization = new("Bearer", await Login(client, "Clientes", "customer"));
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/usuarios/actual")).StatusCode);
    }

    [Fact]
    public async Task Login_requests_are_rate_limited()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        for (var attempt = 0; attempt < 10; attempt++)
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/Usuarios/login", new LoginDTO())).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.PostAsJsonAsync("/api/Usuarios/login", new LoginDTO())).StatusCode);
    }

    [Fact]
    public async Task Public_endpoints_match_the_explicit_allowlist()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        await client.GetAsync("/api/Usuarios/roles");
        var actual = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>().Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null
                && e.Metadata.GetMetadata<IAllowAnonymous>() is not null)
            .SelectMany(e => e.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods
                .Select(method => $"{method} {e.RoutePattern.RawText}".ToLowerInvariant()))
            .Order().ToArray();
        var expected = new[]
        {
            "POST api/Usuarios/login", "POST api/Clientes/login", "POST api/Clientes",
            "POST api/Clientes/registrar-con-token", "GET api/Productos/{id}/cliente",
            "GET api/Productos/cliente", "GET api/Productos/marcas", "GET api/Productos/categorias",
            "GET api/Marcas", "GET api/Marcas/con-imagen", "GET api/Categorias",
            "GET api/tienda/sucursales", "GET api/tienda/productos/{id:int}/disponibilidad",
            "POST api/tienda/sucursales/{id:int}/disponibilidad", "GET api/tienda/productos"
        }.Select(s => s.ToLowerInvariant()).Order().ToArray();
        Assert.Equal(expected, actual);
    }

    private static HttpClient CreateClient(SecurityApiFactory factory) => factory.CreateClient(new()
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    private static async Task<string> Login(HttpClient client, string actor, string name)
    {
        using var response = await client.PostAsJsonAsync($"/api/{actor}/login",
            new LoginDTO { NombreUsuario = name, Contrasena = SecurityApiFactory.Password });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("token").GetString()!;
    }

    [Fact]
    public async Task Every_private_controller_endpoint_rejects_anonymous_requests()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        await client.GetAsync("/api/Usuarios/roles");
        var endpoints = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>().Where(e => e.Metadata.GetMetadata<ControllerActionDescriptor>() is not null
                && e.Metadata.GetMetadata<IAllowAnonymous>() is null).ToArray();
        Assert.NotEmpty(endpoints);
        foreach (var endpoint in endpoints)
        {
            var route = "/" + Regex.Replace(endpoint.RoutePattern.RawText!, @"\{[^}]+\}", "1");
            foreach (var method in endpoint.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods)
            {
                using var request = new HttpRequestMessage(new HttpMethod(method), route)
                {
                    Content = JsonContent.Create(new { })
                };
                using var response = await client.SendAsync(request);
                Assert.True(response.StatusCode == HttpStatusCode.Unauthorized,
                    $"{method} {route}: {response.StatusCode}");
            }
        }
    }

    [Fact]
    public async Task Administrator_routes_reject_employees_and_customers_but_accept_admin()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        foreach (var account in new[] { ("Usuarios", "employee"), ("Clientes", "customer") })
        {
            client.DefaultRequestHeaders.Authorization = new("Bearer", await Login(client, account.Item1, account.Item2));
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/Usuarios/roles")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/Backup/ejecutar", new
            {
            })).StatusCode);
        }
        client.DefaultRequestHeaders.Authorization = new("Bearer", await Login(client, "Usuarios", "admin"));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/Usuarios/roles")).StatusCode);
    }

    [Theory]
    [InlineData("Usuarios", "employee")]
    [InlineData("Clientes", "customer")]
    public async Task Disabled_account_cannot_login_or_use_a_previously_issued_token(string actor, string name)
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        var token = await Login(client, actor, name);
        if (actor == "Usuarios")
            factory.Employee.Activo = false;
        else
            factory.Customers[0].Activo = false;
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/Clientes/1")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync($"/api/{actor}/login",
            new LoginDTO { NombreUsuario = name, Contrasena = SecurityApiFactory.Password })).StatusCode);
    }

    [Fact]
    public async Task Customer_can_read_own_profile_without_hash_but_cannot_access_other_profiles_or_operations()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        client.DefaultRequestHeaders.Authorization = new("Bearer", await Login(client, "Clientes", "customer"));
        using var own = await client.GetAsync("/api/Clientes/1");
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        var body = await own.Content.ReadAsStringAsync();
        Assert.DoesNotContain("contrasena", body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(factory.Customers[0].Contrasena, body);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/Clientes/2")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PutAsJsonAsync("/api/Clientes/2", new ClienteDTO())).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/Ventas", new
        {
        })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/Clientes")).StatusCode);
    }

    [Fact]
    public async Task Employee_profile_response_and_raw_entities_do_not_serialize_passwords()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        client.DefaultRequestHeaders.Authorization = new("Bearer", await Login(client, "Usuarios", "employee"));
        using var response = await client.GetAsync("/api/Clientes/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain("contrasena", await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Contrasena", JsonSerializer.Serialize(factory.Employee));
        Assert.DoesNotContain("Contrasena", JsonSerializer.Serialize(factory.Customers[0]));
    }

    [Fact]
    public async Task Issued_tokens_identify_actor_and_registration_token_works_for_own_profile()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        var employee = new JwtSecurityTokenHandler().ReadJwtToken(await Login(client, "Usuarios", "employee"));
        Assert.Equal("1", employee.Subject);
        Assert.Equal("employee", employee.Claims.Single(c => c.Type == "actor_type").Value);
        Assert.Equal("1", employee.Claims.Single(c => c.Type == "branch_id").Value);
        Assert.Equal("gerente", employee.Claims.Single(c => c.Type == "role").Value);
        using var registration = await client.PostAsJsonAsync("/api/Clientes/registrar-con-token", new ClienteDTO
        {
            Nombre = "New",
            NombreUsuario = " newcustomer ",
            Contrasena = SecurityApiFactory.Password,
            Direccion = "Central",
            Email = "new@example.test",
            Telefono = "12345678"
        });
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);
        var body = await registration.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("token").GetString()!;
        var customer = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal(body.GetProperty("clienteID").GetInt32().ToString(), customer.Subject);
        Assert.Equal("customer", customer.Claims.Single(c => c.Type == "actor_type").Value);
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync($"/api/Clientes/{customer.Subject}")).StatusCode);
    }

    [Fact]
    public async Task Registration_returns_persisted_customer_and_keeps_accounts_isolated_across_login()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        var ids = new List<int> { 1, 2 };
        foreach (var name in new[] { "firstcustomer", "secondcustomer" })
        {
            client.DefaultRequestHeaders.Authorization = null;
            using var registration = await client.PostAsJsonAsync("/api/Clientes/registrar-con-token", new
            {
                Nombre = $" {name} ",
                NombreUsuario = $" {name} ",
                Contrasena = SecurityApiFactory.Password,
                Direccion = " Central ",
                Email = $"{name}@example.test",
                Telefono = "12345678",
                // Public registration must never grant employee privileges.
                RolID = 1,
                Role = "administrador",
                ActorType = "employee"
            });
            Assert.Equal(HttpStatusCode.OK, registration.StatusCode);
            var body = await registration.Content.ReadFromJsonAsync<JsonElement>();
            var usuario = body.GetProperty("usuario");
            var id = usuario.GetProperty("clienteID").GetInt32();
            Assert.Equal(body.GetProperty("clienteID").GetInt32(), id);
            Assert.DoesNotContain(id, ids);
            Assert.Equal(name, usuario.GetProperty("nombre").GetString());
            Assert.Equal(name, usuario.GetProperty("nombreUsuario").GetString());
            Assert.Equal("Central", usuario.GetProperty("direccion").GetString());
            Assert.False(usuario.TryGetProperty("contrasena", out _));
            var token = body.GetProperty("token").GetString()!;
            var claims = new JwtSecurityTokenHandler().ReadJwtToken(token);
            Assert.Equal(id.ToString(), claims.Subject);
            Assert.Equal("customer", claims.Claims.Single(c => c.Type == "actor_type").Value);
            Assert.DoesNotContain(claims.Claims, c => c.Type is "role" or "role_id");

            // Both the registration session and a subsequent login resolve the same profile.
            foreach (var sessionToken in new[] { token, await Login(client, "Clientes", name) })
            {
                client.DefaultRequestHeaders.Authorization = new("Bearer", sessionToken);
                using var profile = await client.GetAsync($"/api/Clientes/{id}");
                Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
                var persisted = await profile.Content.ReadFromJsonAsync<JsonElement>();
                Assert.Equal(usuario.ToString(), persisted.ToString());
                foreach (var otherId in ids)
                    Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync($"/api/Clientes/{otherId}")).StatusCode);
                Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/Usuarios/roles")).StatusCode);
            }
            ids.Add(id);
        }
    }

    [Fact]
    public async Task Role_or_branch_changes_invalidate_existing_employee_token()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        var token = await Login(client, "Usuarios", "employee");
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);
        factory.Employee.Rol.Nombre = "Administrador";
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/Clientes/1")).StatusCode);
        factory.Employee.Rol.Nombre = "Gerente";
        factory.Employee.SucursalID = 2;
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/Clientes/1")).StatusCode);
    }

    [Fact]
    public async Task Tampered_token_is_rejected()
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        var token = await Login(client, "Clientes", "customer");
        var parts = token.Split('.');
        parts[2] = (parts[2][0] == 'A' ? "B" : "A") + parts[2][1..];
        client.DefaultRequestHeaders.Authorization = new("Bearer", string.Join('.', parts));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/Clientes/1")).StatusCode);
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("expired")]
    [InlineData("wrong-audience")]
    public async Task Legacy_expired_and_wrong_audience_tokens_are_rejected(string kind)
    {
        using var factory = new SecurityApiFactory();
        using var client = CreateClient(factory);
        var original = new JwtSecurityTokenHandler().ReadJwtToken(await Login(client, "Clientes", "customer"));
        var config = factory.Services.GetRequiredService<IConfiguration>();
        var token = new JwtSecurityToken(config["Jwt:Issuer"],
            kind == "wrong-audience" ? "Another-application" : config["Jwt:Audience"],
            kind == "legacy" ? [] : original.Claims.Where(c =>
                c.Type is not ("aud" or "iss" or "nbf" or "exp" or "iat")),
            DateTime.UtcNow.AddHours(-2), DateTime.UtcNow.AddMinutes(kind == "expired" ? -30 : 30),
            new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Secret"]!)),
                SecurityAlgorithms.HmacSha256));
        client.DefaultRequestHeaders.Authorization = new("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/Clientes/1")).StatusCode);
    }
}