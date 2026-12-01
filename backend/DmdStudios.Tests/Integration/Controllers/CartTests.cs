using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Carts;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Controllers;

[Collection("Integration Tests")]
public class CartTests
{
    private readonly HttpClient _client;

    public CartTests(IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task CartLifecycle_WorksCorrectly()
    {
        var token = await AuthenticationHelper.GetTokenAsync(
            _client,
            TestUsers.Customer.Email);

        // Clear cart before testing
        var clearResponse = await SendAsync(
            HttpMethod.Delete,
            "/api/cart",
            token);

        Assert.True(clearResponse.IsSuccessStatusCode);

        // Add product
        var addResponse = await SendAsync(
            HttpMethod.Post,
            "/api/cart/items",
            token,
            new AddCartItemRequest
            {
                ProductId = 1,
                Quantity = 2
            });

        Assert.True(addResponse.IsSuccessStatusCode);

        var cart = await addResponse.Content
            .ReadFromJsonAsync<CartDto>();

        Assert.NotNull(cart);
        Assert.Single(cart.Items);
        Assert.Equal(2L, cart.TotalQuantity);
        Assert.Equal(2998m, cart.Subtotal);
        Assert.Equal(2998m, cart.TotalAmount);

        var itemId = cart.Items.Single().Id;

        // Update quantity
        var updateResponse = await SendAsync(
            HttpMethod.Put,
            $"/api/cart/items/{itemId}",
            token,
            new UpdateCartItemRequest
            {
                Quantity = 3
            });

        Assert.Equal(
            HttpStatusCode.OK,
            updateResponse.StatusCode);

        cart = await updateResponse.Content
            .ReadFromJsonAsync<CartDto>();

        Assert.NotNull(cart);
        Assert.Equal(3L, cart.TotalQuantity);
        Assert.Equal(4497m, cart.TotalAmount);

        // Remove item
        var removeResponse = await SendAsync(
            HttpMethod.Delete,
            $"/api/cart/items/{itemId}",
            token);

        Assert.True(removeResponse.IsSuccessStatusCode);

        // Verify empty cart
        var getResponse = await SendAsync(
            HttpMethod.Get,
            "/api/cart",
            token);

        Assert.Equal(
            HttpStatusCode.OK,
            getResponse.StatusCode);

        cart = await getResponse.Content
            .ReadFromJsonAsync<CartDto>();

        Assert.NotNull(cart);
        Assert.Empty(cart.Items);
        Assert.Equal(0m, cart.TotalAmount);
    }

    [Fact]
    public async Task AddItem_InsufficientStock_ReturnsConflict()
    {
        var token = await AuthenticationHelper.GetTokenAsync(
            _client,
            TestUsers.Customer.Email);

        var response = await SendAsync(
            HttpMethod.Post,
            "/api/cart/items",
            token,
            new AddCartItemRequest
            {
                ProductId = 1,
                Quantity = 1000
            });

        Assert.Equal(
            HttpStatusCode.Conflict,
            response.StatusCode);
    }

    [Fact]
    public async Task AddItem_InvalidQuantity_ReturnsBadRequest()
    {
        var token = await AuthenticationHelper.GetTokenAsync(
            _client,
            TestUsers.Customer.Email);

        var response = await SendAsync(
            HttpMethod.Post,
            "/api/cart/items",
            token,
            new AddCartItemRequest
            {
                ProductId = 1,
                Quantity = 0
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string url,
        string token,
        object? body = null)
    {
        using var request = new HttpRequestMessage(
            method,
            url);

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token);

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await _client.SendAsync(request);
    }
}