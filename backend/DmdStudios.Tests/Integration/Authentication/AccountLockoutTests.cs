using System.Net;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Auth;
using DmdStudios.Infrastructure.Identity;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace DmdStudios.Tests.Integration.Auth;

[Collection("Integration Tests")]
public class AccountLockoutTests
{
    private readonly IntegrationTestFixture _fixture;
    private readonly HttpClient _client;

    public AccountLockoutTests(
        IntegrationTestFixture fixture)
    {
        _fixture = fixture;
        _client = fixture.Client;
    }

    [Fact]
    public async Task Login_AfterFiveFailedAttempts_ShouldLockAccount()
    {
        var email = $"{Guid.NewGuid():N}@integration.test";

        var registerRequest = new RegisterRequest
        {
            FirstName = "Lockout",
            LastName = "Test",
            Email = email,
            Password = TestUsers.Password,
            ConfirmPassword = TestUsers.Password
        };

        using var registerResponse =
            await _client.PostAsJsonAsync(
                "/api/auth/register",
                registerRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);

        var invalidLogin = new LoginRequest
        {
            Email = email,
            Password = "WrongPassword!2026"
        };

        for (var i = 0; i < 5; i++)
        {
            using var response =
                await _client.PostAsJsonAsync(
                    "/api/auth/login",
                    invalidLogin);

            Assert.Equal(
                HttpStatusCode.Unauthorized,
                response.StatusCode);
        }

        using (var scope =
            _fixture.Factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<
                    UserManager<ApplicationUser>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);
            Assert.True(
                await userManager.IsLockedOutAsync(user));

            Assert.NotNull(user.LockoutEnd);
            Assert.True(
                user.LockoutEnd.Value > DateTimeOffset.UtcNow);
        }

        var validLogin = new LoginRequest
        {
            Email = email,
            Password = TestUsers.Password
        };

        using var lockedResponse =
            await _client.PostAsJsonAsync(
                "/api/auth/login",
                validLogin);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            lockedResponse.StatusCode);
    }
}