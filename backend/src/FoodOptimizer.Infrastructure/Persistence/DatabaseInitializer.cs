using FoodOptimizer.Domain.Entities;
using FoodOptimizer.Infrastructure.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FoodOptimizer.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    /// <summary>
    /// Applies migrations (or creates the database if none exist yet) and seeds the demo user.
    /// Recipes and ingredients are seeded by the migration itself via HasData.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;
        var db = provider.GetRequiredService<AppDbContext>();
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DatabaseInitializer).FullName!);

        if (db.Database.GetMigrations().Any())
        {
            await db.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            logger.LogWarning(
                "No EF Core migrations found, so the database is being created with EnsureCreated. " +
                "Run 'dotnet ef migrations add InitialCreate' to use migrations (see README).");
            await db.Database.EnsureCreatedAsync(cancellationToken);
        }

        await SeedDemoUserAsync(db, provider, logger, cancellationToken);
    }

    private static async Task SeedDemoUserAsync(
        AppDbContext db,
        IServiceProvider provider,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        var demo = provider.GetRequiredService<IOptions<DemoUserOptions>>().Value;
        if (string.IsNullOrWhiteSpace(demo.Username) || string.IsNullOrWhiteSpace(demo.Password))
        {
            return;
        }

        if (await db.Users.AnyAsync(u => u.Username == demo.Username, cancellationToken))
        {
            return;
        }

        var hasher = provider.GetRequiredService<IPasswordHasher<AppUser>>();
        var user = new AppUser { Username = demo.Username, CreatedAtUtc = DateTime.UtcNow };
        user.PasswordHash = hasher.HashPassword(user, demo.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded demo user '{Username}'.", demo.Username);
    }
}
