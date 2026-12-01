using DmdStudios.Infrastructure.Data;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DmdStudios.Tests.Integration.Database;

[Collection("Integration Tests")]
public class DatabaseConnectionTests
{
    private readonly IntegrationTestFixture _fixture;

    public DatabaseConnectionTests(
        IntegrationTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Database_ShouldBeAccessible()
    {
        using var scope = _fixture.Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var canConnect = await context.Database.CanConnectAsync();

        Assert.True(canConnect);
    }

    [Fact]
    public void Database_ShouldUseTestDatabase()
    {
        using var scope = _fixture.Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var databaseName = context.Database
            .GetDbConnection()
            .Database;

        Assert.Equal(
            TestDatabaseSettings.DatabaseName,
            databaseName);
    }

    [Fact]
    public async Task Database_ShouldHaveAppliedMigrations()
    {
        using var scope = _fixture.Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var migrations = await context.Database
            .GetAppliedMigrationsAsync();

        Assert.NotEmpty(migrations);
    }

    [Fact]
    public async Task Database_ShouldHaveNoPendingMigrations()
    {
        using var scope = _fixture.Factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var pendingMigrations = await context.Database
            .GetPendingMigrationsAsync();

        Assert.Empty(pendingMigrations);
    }

    [Fact]
    public void Application_ShouldUseTestingEnvironment()
    {
        var environment = _fixture.Factory.Services
            .GetRequiredService<IHostEnvironment>();

        Assert.Equal(
            "Testing",
            environment.EnvironmentName);
    }
}