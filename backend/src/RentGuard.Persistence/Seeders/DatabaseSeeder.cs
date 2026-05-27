using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RentGuard.Persistence.Context;

namespace RentGuard.Persistence.Seeders;

/// <summary>
/// Database seeder entry point.
/// Runs migrations and seeds initial data on startup.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            logger.LogInformation("Starting database migration and seeding...");

            await context.Database.MigrateAsync();

            logger.LogInformation("Database migration completed successfully.");

            // Future seeders will be called here:
            // await UserSeeder.SeedAsync(context, logger);
            // await RoleSeeder.SeedAsync(context, logger);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}
