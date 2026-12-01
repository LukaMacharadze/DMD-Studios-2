using System.Net;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Auth;
using DmdStudios.Application.DTOs.Users;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Auth;

[Collection("Integration Tests")]
public class TokenRevocationTests
{
    private readonly HttpClient _client;

    public TokenRevocationTests(
        IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task ChangePassword_ShouldInvalidateOldToken()
    {
        var email = $"{Guid.NewGuid():N}@integration.test";

        const string newPassword = "NewIntegration!2026";

        var registerRequest = new RegisterRequest
        {
            FirstName = "Token",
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

        var auth = await AuthenticationHelper.LoginAsync(
            _client,
            email);

        var oldToken = auth.Token;

        using var initialResponse =
            await GetCurrentUserAsync(oldToken);

        Assert.Equal(
            HttpStatusCode.OK,
            initialResponse.StatusCode);

        var changePassword = new ChangePasswordRequest
        {
            CurrentPassword = TestUsers.Password,
            NewPassword = newPassword,
            ConfirmNewPassword = newPassword
        };

       using var changeRequest = new HttpRequestMessage(
    HttpMethod.Put,
    "/api/users/me/password")
{
    Content = JsonContent.Create(changePassword)
};
        AuthenticationHelper.SetAuthorization(
            changeRequest,
            oldToken);

        using var changeResponse =
            await _client.SendAsync(changeRequest);

        Assert.Equal(
            HttpStatusCode.NoContent,
            changeResponse.StatusCode);

        using var oldTokenResponse =
            await GetCurrentUserAsync(oldToken);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            oldTokenResponse.StatusCode);

        var newAuth = await AuthenticationHelper.LoginAsync(
            _client,
            email,
            newPassword);

        Assert.NotEqual(oldToken, newAuth.Token);

        using var newTokenResponse =
            await GetCurrentUserAsync(newAuth.Token);

        Assert.Equal(
            HttpStatusCode.OK,
            newTokenResponse.StatusCode);
    }

    private async Task<HttpResponseMessage> GetCurrentUserAsync(
        string token)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/auth/me");

        AuthenticationHelper.SetAuthorization(
            request,
            token);

        return await _client.SendAsync(request);
    }
}