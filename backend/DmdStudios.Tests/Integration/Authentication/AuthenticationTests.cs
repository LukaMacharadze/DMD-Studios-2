using System.Net;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Auth;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Auth;

[Collection("Integration Tests")]
public class AuthenticationTests
{
    private readonly HttpClient _client;

    public AuthenticationTests(
        IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Theory]
    [InlineData(TestUsers.Admin.Email, "Admin")]
    [InlineData(TestUsers.Manager.Email, "Manager")]
    [InlineData(TestUsers.Customer.Email, "Customer")]
    [InlineData(TestUsers.SecondCustomer.Email, "Customer")]
    public async Task Login_WithValidCredentials_ShouldSucceed(
        string email,
        string expectedRole)
    {
        var result = await AuthenticationHelper.LoginAsync(
            _client,
            email);

        Assert.NotEqual(Guid.Empty, result.UserId);
        Assert.Equal(email, result.Email);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.Contains(expectedRole, result.Roles);
        Assert.True(result.ExpiresAt > DateTime.UtcNow);
    }

    [Fact]
    public async Task Login_WithUnknownEmail_ShouldReturnUnauthorized()
    {
        var request = new LoginRequest
        {
            Email = $"{Guid.NewGuid():N}@integration.test",
            Password = TestUsers.Password
        };

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            request);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task Login_WithInvalidEmail_ShouldReturnBadRequest()
    {
        var request = new LoginRequest
        {
            Email = "invalid-email",
            Password = TestUsers.Password
        };

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task Login_WithEmptyPassword_ShouldReturnBadRequest()
    {
        var request = new LoginRequest
        {
            Email = TestUsers.Customer.Email,
            Password = string.Empty
        };

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/login",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task GetCurrentUser_WithoutToken_ShouldReturnUnauthorized()
    {
        using var response = await _client.GetAsync(
            "/api/auth/me");

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task GetCurrentUser_WithInvalidToken_ShouldReturnUnauthorized()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/auth/me");

        AuthenticationHelper.SetAuthorization(
            request,
            "invalid-jwt-token");

        using var response = await _client.SendAsync(request);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Theory]
    [InlineData(TestUsers.Admin.Email, "Admin")]
    [InlineData(TestUsers.Manager.Email, "Manager")]
    [InlineData(TestUsers.Customer.Email, "Customer")]
    public async Task GetCurrentUser_WithValidToken_ShouldReturnUser(
        string email,
        string expectedRole)
    {
        var auth = await AuthenticationHelper.LoginAsync(
            _client,
            email);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            "/api/auth/me");

        AuthenticationHelper.SetAuthorization(
            request,
            auth.Token);

        using var response = await _client.SendAsync(request);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var user = await response.Content
            .ReadFromJsonAsync<UserDto>();

        Assert.NotNull(user);
        Assert.Equal(auth.UserId, user.Id);
        Assert.Equal(email, user.Email);
        Assert.True(user.IsActive);
        Assert.Contains(expectedRole, user.Roles);
    }
}