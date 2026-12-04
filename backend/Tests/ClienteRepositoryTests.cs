using Business.Utils;
using Data;
using Data.Repositories.Implementations.Ventas;
using Entities.Ventas;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace StoreOnline.Tests;

public sealed class ClienteRepositoryTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Password_change_is_saved_and_omitted_password_preserves_existing_hash(bool changePassword)
    {
        // This test checks persistence of the assigned field, not relational PostgreSQL behavior.
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var oldHash = PasswordHasher.HashPassword("Old-password");
        var newHash = PasswordHasher.HashPassword("New-password");
        await using (var context = new AppDbContext(options))
        {
            context.Clientes.Add(new Cliente { ClienteID = 1, Contrasena = oldHash });
            await context.SaveChangesAsync();
            await new ClienteRepository(context).ActualizarAsync(new Cliente
            {
                ClienteID = 1,
                Nombre = "Updated",
                Contrasena = changePassword ? newHash : ""
            });
        }
        await using var reloaded = new AppDbContext(options);
        var stored = await reloaded.Clientes.SingleAsync();
        Assert.Equal(changePassword ? newHash : oldHash, stored.Contrasena);
        Assert.True(PasswordHasher.VerifyPassword(changePassword ? "New-password" : "Old-password", stored.Contrasena));
        if (changePassword)
            Assert.False(PasswordHasher.VerifyPassword("Old-password", stored.Contrasena));
    }
}