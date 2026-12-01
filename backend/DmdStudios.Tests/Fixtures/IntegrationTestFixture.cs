using DmdStudios.Infrastructure.Data;
using DmdStudios.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DmdStudios.Tests.Fixtures;

public class IntegrationTestFixture : IAsyncLifetime
{
    public CustomWebApplicationFactory Factory
    {
        get;
    } = new();

    public HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        using var scope = Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var connection = context.Database.GetDbConnection();

        if (!string.Equals(
                connection.Database,
                TestDatabaseSettings.DatabaseName,
                StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Integration tests cannot use a non-test database.");
        }

        await context.Database.MigrateAsync();

await TestDatabaseReset.ResetAsync(context);

await TestDataSeeder.SeedAsync(Factory.Services);

Client = Factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        Client?.Dispose();

        await Factory.DisposeAsync();
    }
}