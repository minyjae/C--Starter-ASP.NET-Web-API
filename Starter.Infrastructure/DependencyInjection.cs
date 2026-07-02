// Starter.Infrastructure/DependencyInjection.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Starter.Domain.Interfaces;
using Starter.Infrastructure.Data;
using Starter.Infrastructure.Repositories;
using Starter.Infrastructure.Services;
using Starter.Application.Interfaces;

namespace Starter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Use timestamp without time zone (store UTC directly, no timezone conversion)
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var connectionString = ParsePostgresConnection();

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();

        // Auth Services
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }

    /// <summary>
    /// Accepts both URI format (postgresql://user:pass@host:port/db)
    /// and ADO.NET format (Host=...;Port=...;Database=...;Username=...;Password=...).
    /// Reads DATABASE_URL first (Railway/Render convention), then POSTGRES_CONNECTION.
    /// </summary>
    private static string ParsePostgresConnection()
    {
        var raw = Environment.GetEnvironmentVariable("DATABASE_URL")
            ?? Environment.GetEnvironmentVariable("POSTGRES_CONNECTION")
            ?? throw new InvalidOperationException("POSTGRES_CONNECTION is not set.");

        if (raw.StartsWith("postgresql://") || raw.StartsWith("postgres://"))
        {
            var uri = new Uri(raw);
            var userInfo = uri.UserInfo.Split(':');
            var username = userInfo[0];
            var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
            var database = uri.AbsolutePath.TrimStart('/');
            return $"Host={uri.Host};Port={uri.Port};Database={database};Username={username};Password={password}";
        }

        return raw;
    }
}
