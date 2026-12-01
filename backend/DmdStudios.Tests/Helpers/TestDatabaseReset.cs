using DmdStudios.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Tests.Helpers;

public static class TestDatabaseReset
{
    public static async Task ResetAsync(
        ApplicationDbContext context)
    {
        var connection = context.Database.GetDbConnection();

        if (!string.Equals(
                connection.Database,
                TestDatabaseSettings.DatabaseName,
                StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Database reset is allowed only for the test database.");
        }

        await context.Database.ExecuteSqlRawAsync(
            """
            DO $$
            DECLARE
                table_names text;
            BEGIN
                SELECT string_agg(
                    format('%I.%I', schemaname, tablename),
                    ', '
                )
                INTO table_names
                FROM pg_tables
                WHERE schemaname = 'public'
                  AND tablename <> '__EFMigrationsHistory';

                IF table_names IS NOT NULL THEN
                    EXECUTE 'TRUNCATE TABLE '
                        || table_names
                        || ' RESTART IDENTITY';
                END IF;
            END $$;
            """);

        context.ChangeTracker.Clear();
    }
}