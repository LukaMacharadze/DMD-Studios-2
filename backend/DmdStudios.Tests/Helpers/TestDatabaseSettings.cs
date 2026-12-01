using Microsoft.Extensions.Configuration;
using Npgsql;

namespace DmdStudios.Tests.Helpers;

public static class TestDatabaseSettings
{
    public const string DatabaseName = "DmdStudiosTestDb";

    public static string GetConnectionString()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<TestDatabaseSettingsMarker>()
            .Build();

        var connectionString = configuration
            .GetConnectionString("TestConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Test database connection string is not configured.");
        }

        var connectionBuilder =
            new NpgsqlConnectionStringBuilder(connectionString);

        if (!string.Equals(
                connectionBuilder.Database,
                DatabaseName,
                StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Integration tests must use '{DatabaseName}' only.");
        }

        return connectionBuilder.ConnectionString;
    }
}

internal sealed class TestDatabaseSettingsMarker
{
}