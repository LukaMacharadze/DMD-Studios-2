using DmdStudios.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DmdStudios.Infrastructure.Data.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var services = scope.ServiceProvider;

        var context = services
            .GetRequiredService<ApplicationDbContext>();

        var roleManager = services
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var userManager = services
            .GetRequiredService<UserManager<ApplicationUser>>();

        var configuration = services
            .GetRequiredService<IConfiguration>();

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        try
        {
            // Identity
            await RoleSeeder.SeedAsync(roleManager);

            await AdminSeeder.SeedAsync(
                userManager,
                configuration);

            // Reference data
            await CategorySeeder.SeedAsync(context);

            await BrandSeeder.SeedAsync(context);

            await MaterialSeeder.SeedAsync(context);

            await ColorSeeder.SeedAsync(context);

            await DeliveryMethodSeeder.SeedAsync(context);

            // Products and inventory
            await ProductSeeder.SeedAsync(context);

            // Commit transaction
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }
    }
}