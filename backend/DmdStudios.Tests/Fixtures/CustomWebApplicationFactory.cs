using System.Security.Cryptography;
using DmdStudios.Tests.Helpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace DmdStudios.Tests.Fixtures;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly string _connectionString =
        TestDatabaseSettings.GetConnectionString();

    private readonly string _jwtSecret =
        Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));

    protected override IHost CreateHost(
        IHostBuilder builder)
    {
        builder.ConfigureHostConfiguration(config =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["environment"] = "Testing",

                    ["ConnectionStrings:DefaultConnection"] =
                        _connectionString,

                    ["Jwt:SecretKey"] = _jwtSecret,

                    ["Jwt:Issuer"] = "DmdStudios.TestApi",

                    ["Jwt:Audience"] = "DmdStudios.TestClient",

                    ["Jwt:ExpirationInMinutes"] = "30"
                });
        });

        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}