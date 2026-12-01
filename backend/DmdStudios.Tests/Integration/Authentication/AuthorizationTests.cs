using System.Net;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Auth;

[Collection("Integration Tests")]
public class AuthorizationTests
{
    private readonly HttpClient _client;

    public AuthorizationTests(
        IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Theory]
    [InlineData("/api/users")]
    [InlineData("/api/inventories")]
    [InlineData("/api/orders")]
    [InlineData("/api/cart")]
    public async Task ProtectedEndpoint_WithoutToken_ShouldReturnUnauthorized(
        string endpoint)
    {
        using var response = await _client.GetAsync(endpoint);

        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Theory]
    [InlineData(TestUsers.Admin.Email, "/api/users", 200)]
    [InlineData(TestUsers.Manager.Email, "/api/users", 403)]
    [InlineData(TestUsers.Customer.Email, "/api/users", 403)]

    [InlineData(TestUsers.Admin.Email, "/api/inventories", 200)]
    [InlineData(TestUsers.Manager.Email, "/api/inventories", 200)]
    [InlineData(TestUsers.Customer.Email, "/api/inventories", 403)]

    [InlineData(TestUsers.Admin.Email, "/api/orders", 200)]
    [InlineData(TestUsers.Manager.Email, "/api/orders", 403)]
    [InlineData(TestUsers.Customer.Email, "/api/orders", 403)]

    [InlineData(TestUsers.Admin.Email, "/api/cart", 403)]
    [InlineData(TestUsers.Manager.Email, "/api/cart", 403)]
    [InlineData(TestUsers.Customer.Email, "/api/cart", 200)]
    public async Task ProtectedEndpoint_ShouldRespectUserRole(
        string email,
        string endpoint,
        int expectedStatusCode)
    {
        var token = await AuthenticationHelper.GetTokenAsync(
            _client,
            email);

        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            endpoint);

        AuthenticationHelper.SetAuthorization(
            request,
            token);

        using var response = await _client.SendAsync(request);

        Assert.Equal(
            (HttpStatusCode)expectedStatusCode,
            response.StatusCode);
    }

    [Theory]
    [InlineData("/api/products")]
    [InlineData("/api/categories")]
    [InlineData("/api/brands")]
    [InlineData("/api/delivery-methods")]
    public async Task PublicEndpoint_WithoutToken_ShouldReturnOk(
        string endpoint)
    {
        using var response = await _client.GetAsync(endpoint);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }
}