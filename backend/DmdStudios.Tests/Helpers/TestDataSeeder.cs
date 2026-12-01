using DmdStudios.Infrastructure.Data;
using DmdStudios.Infrastructure.Data.Seed;
using DmdStudios.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DmdStudios.Tests.Helpers;

public static class TestDataSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        if (context.Database.GetDbConnection().Database
            != TestDatabaseSettings.DatabaseName)
        {
            throw new InvalidOperationException(
                "Test seeding requires the test database.");
        }

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        await RoleSeeder.SeedAsync(roleManager);

        await CreateUserAsync(
            userManager,
            TestUsers.Admin.Email,
            TestUsers.Admin.FirstName,
            TestUsers.Admin.LastName,
            TestUsers.Admin.Role);

        await CreateUserAsync(
            userManager,
            TestUsers.Manager.Email,
            TestUsers.Manager.FirstName,
            TestUsers.Manager.LastName,
            TestUsers.Manager.Role);

        await CreateUserAsync(
            userManager,
            TestUsers.Customer.Email,
            TestUsers.Customer.FirstName,
            TestUsers.Customer.LastName,
            TestUsers.Customer.Role);

        await CreateUserAsync(
            userManager,
            TestUsers.SecondCustomer.Email,
            TestUsers.SecondCustomer.FirstName,
            TestUsers.SecondCustomer.LastName,
            TestUsers.SecondCustomer.Role);

        await CategorySeeder.SeedAsync(context);
await BrandSeeder.SeedAsync(context);
await MaterialSeeder.SeedAsync(context);
await ColorSeeder.SeedAsync(context);
await DeliveryMethodSeeder.SeedAsync(context);
await ProductSeeder.SeedAsync(context);

await transaction.CommitAsync();
    }

    private static async Task CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string firstName,
        string lastName,
        string role)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = email,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                EmailConfirmed = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createResult = await userManager.CreateAsync(
                user,
                TestUsers.Password);

            EnsureSucceeded(createResult);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult = await userManager.AddToRoleAsync(
                user,
                role);

            EnsureSucceeded(roleResult);
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join(
            "; ",
            result.Errors.Select(x => x.Description));

        throw new InvalidOperationException(errors);
    }
}