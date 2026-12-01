using System.Net;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Auth;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Auth;

[Collection("Integration Tests")]
public class RegistrationTests
{
    private readonly HttpClient _client;

    public RegistrationTests(
        IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    private static RegisterRequest CreateValidRequest()
    {
        return new RegisterRequest
        {
            FirstName = "Integration",
            LastName = "Customer",
            Email = $"{Guid.NewGuid():N}@integration.test",
            Password = TestUsers.Password,
            ConfirmPassword = TestUsers.Password
        };
    }

    [Fact]
    public async Task Register_WithValidData_ShouldCreateCustomer()
    {
        var request = CreateValidRequest();

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            request);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<AuthResponse>();

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.UserId);
        Assert.Equal(request.Email, result.Email);
        Assert.Equal(request.FirstName, result.FirstName);
        Assert.Equal(request.LastName, result.LastName);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));

        Assert.Single(result.Roles);
        Assert.Contains("Customer", result.Roles);
    }

    [Fact]
    public async Task Register_WithExistingEmail_ShouldReturnConflict()
    {
        var request = CreateValidRequest();

        request.Email = TestUsers.Customer.Email;

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            request);

        Assert.Equal(
            HttpStatusCode.Conflict,
            response.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_ShouldReturnBadRequest()
    {
        var request = CreateValidRequest();

        request.Email = "invalid-email";

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task Register_WithWeakPassword_ShouldReturnBadRequest()
    {
        var request = CreateValidRequest();

        request.Password = "123";
        request.ConfirmPassword = "123";

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task Register_WithMismatchedPasswords_ShouldReturnBadRequest()
    {
        var request = CreateValidRequest();

        request.ConfirmPassword = "DifferentPassword!2026";

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task Register_WithEmptyFirstName_ShouldReturnBadRequest()
    {
        var request = CreateValidRequest();

        request.FirstName = string.Empty;

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            request);

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task RegisteredUser_ShouldBeAbleToLogin()
    {
        var request = CreateValidRequest();

        using var response = await _client.PostAsJsonAsync(
            "/api/auth/register",
            request);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        var result = await AuthenticationHelper.LoginAsync(
            _client,
            request.Email,
            request.Password);

        Assert.Equal(request.Email, result.Email);
        Assert.Contains("Customer", result.Roles);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }
}