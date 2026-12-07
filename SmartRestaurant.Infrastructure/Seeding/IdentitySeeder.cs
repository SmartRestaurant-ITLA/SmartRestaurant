using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartRestaurant.Application.Interfaces.Repositories;
using SmartRestaurant.Application.Security;
using SmartRestaurant.Domain.Entities;

namespace SmartRestaurant.Infrastructure.Seeding;

public static class IdentitySeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        // Administrador
        await EnsureUserAsync(
            userRepository,
            hasher,
            configuration["SeedAdmin:Email"],
            configuration["SeedAdmin:FullName"] ?? "Administrador",
            AppRoles.Administrador,
            configuration["SeedAdmin:Password"],
            ct);

        // Usuarios de prueba, uno por rol
        var testPassword = configuration["SeedUsers:Password"];
        foreach (var role in AppRoles.All.Where(role => role != AppRoles.Administrador))
        {
            await EnsureUserAsync(
                userRepository,
                hasher,
                configuration[$"SeedUsers:{role}"],
                $"Usuario {role}",
                role,
                testPassword,
                ct);
        }
    }

    private static async Task EnsureUserAsync(
        IUserRepository userRepository,
        IPasswordHasher<User> hasher,
        string? email,
        string fullName,
        string role,
        string? password,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (await userRepository.GetByEmailAsync(normalizedEmail, ct) is not null)
        {
            return;
        }

        var user = new User(normalizedEmail, fullName, role, "pendiente");
        user.ChangePasswordHash(hasher.HashPassword(user, password));

        var now = DateTime.UtcNow;
        user.CreatedAt = now;
        user.UpdatedAt = now;

        await userRepository.AddAsync(user, ct);
    }
}