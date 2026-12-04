using Business.Utils;
using Data.Repositories.Interfaces.Usuarios;
using Data.Repositories.Interfaces.Ventas;
using Entities.Sucursales;
using Entities.Usuarios;
using Entities.Ventas;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace StoreOnline.Tests;

public sealed class SecurityApiFactory : WebApplicationFactory<Program>
{
    public const string Password = "Security-test-password";
    private static readonly string PasswordHash = PasswordHasher.HashPassword(Password);
    public Usuario Employee
    {
        get;
    } = new()
    {
        UsuarioID = 1,
        Nombre = "Employee",
        NombreUsuario = "employee",
        Activo = true,
        Contrasena = PasswordHash,
        RolID = 1,
        Rol = new Rol { RolID = 1, Nombre = "Gerente" },
        SucursalID = 1,
        Sucursal = new Sucursal { SucursalID = 1, Nombre = "Central" }
    };
    public Usuario Admin
    {
        get;
    } = new()
    {
        UsuarioID = 2,
        Nombre = "Admin",
        NombreUsuario = "admin",
        Activo = true,
        Contrasena = PasswordHash,
        RolID = 2,
        Rol = new Rol { RolID = 2, Nombre = "Administrador" },
        SucursalID = 1,
        Sucursal = new Sucursal { SucursalID = 1, Nombre = "Central" }
    };
    public List<Cliente> Customers
    {
        get;
    } =
    [
        new() { ClienteID = 1, Nombre = "Client", NombreUsuario = "customer", Contrasena = PasswordHash,
            Activo = true, Email = "client@example.test", Telefono = "12345678", Direccion = "Central" },
        new() { ClienteID = 2, Nombre = "Other", NombreUsuario = "other", Contrasena = PasswordHash, Activo = true }
    ];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=127.0.0.1;Port=1;Database=testing;Username=testing");
        builder.UseSetting("Jwt:Secret", "StoreOnline-Test-Only-Signing-Key-At-Least-32-Bytes");
        builder.UseSetting("Jwt:Issuer", "StoreOnline.Tests");
        builder.UseSetting("Jwt:Audience", "StoreOnline.Tests");
        builder.ConfigureTestServices(services =>
        {
            var users = new Mock<IUsuarioRepository>();
            users.Setup(r => r.ObtenerPorNombreDeUsuarioAsync(It.IsAny<string>()))
                .ReturnsAsync((string name) => new[] { Employee, Admin }.FirstOrDefault(u => u.NombreUsuario == name));
            users.Setup(r => r.ObtenerPorIdAsync(It.IsAny<int>()))
                .ReturnsAsync((int id) => new[] { Employee, Admin }.FirstOrDefault(u => u.UsuarioID == id));
            users.Setup(r => r.RegistrarInicioSesion(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>()))
                .Returns(Task.CompletedTask);
            users.Setup(r => r.ObtenerRolesAsync()).ReturnsAsync([Employee.Rol, Admin.Rol]);
            var clients = new Mock<IClienteRepository>();
            clients.Setup(r => r.ObtenerPorNombreDeUsuarioAsync(It.IsAny<string>()))
                .ReturnsAsync((string name) => Customers.FirstOrDefault(c => c.NombreUsuario == name));
            clients.Setup(r => r.ObtenerPorIdAsync(It.IsAny<int>()))
                .ReturnsAsync((int id) => Customers.FirstOrDefault(c => c.ClienteID == id));
            clients.Setup(r => r.AgregarAsync(It.IsAny<Cliente>())).Callback<Cliente>(c =>
            {
                c.ClienteID = Customers.Max(c => c.ClienteID) + 1;
                Customers.Add(c);
            }).Returns(Task.CompletedTask);
            services.RemoveAll<IUsuarioRepository>();
            services.RemoveAll<IClienteRepository>();
            services.AddSingleton(users.Object);
            services.AddSingleton(clients.Object);
        });
    }
}