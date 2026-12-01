using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Carts;
using DmdStudios.Application.DTOs.Orders;
using DmdStudios.Application.DTOs.Inventories;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Controllers;

[Collection("Integration Tests")]
public class OrderTests
{
    private readonly HttpClient _client;

    public OrderTests(IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task OrderLifecycle_UpdatesInventoryCorrectly()
    {
        var customerToken =
            await AuthenticationHelper.GetTokenAsync(
                _client,
                TestUsers.Customer.Email);

        var adminToken =
            await AuthenticationHelper.GetTokenAsync(
                _client,
                TestUsers.Admin.Email);

        const int productId = 1;
        const int quantity = 2;

        // Get initial stock
        var initialQuantity = await GetStockAsync(
            productId,
            adminToken);

        // Clear cart
        var clearResponse = await SendAsync(
            HttpMethod.Delete,
            "/api/cart",
            customerToken);

        Assert.True(clearResponse.IsSuccessStatusCode);

        // Add product to cart
        var addResponse = await SendAsync(
            HttpMethod.Post,
            "/api/cart/items",
            customerToken,
            new AddCartItemRequest
            {
                ProductId = productId,
                Quantity = quantity
            });

        Assert.True(addResponse.IsSuccessStatusCode);

        // Create order
        var createResponse = await SendAsync(
            HttpMethod.Post,
            "/api/orders",
            customerToken,
            new CreateOrderRequest
            {
                DeliveryMethodId = 2,
                RecipientName = "Integration Customer",
                RecipientPhone = "+995555123456",
                ShippingCity = "Tbilisi",
                ShippingAddress = "Test Street 10",
                CustomerNote = "Integration test order"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var order = await createResponse.Content
            .ReadFromJsonAsync<OrderDto>();

        Assert.NotNull(order);
        Assert.Equal("Pending", order.Status);
        Assert.Equal(2998m, order.Subtotal);
        Assert.Equal(30m, order.DeliveryFee);
        Assert.Equal(3028m, order.TotalAmount);

        // Verify stock deduction
        var stockAfterOrder = await GetStockAsync(
            productId,
            adminToken);

        Assert.Equal(
            initialQuantity - quantity,
            stockAfterOrder);

        // Verify empty cart
        var cartResponse = await SendAsync(
            HttpMethod.Get,
            "/api/cart",
            customerToken);

        Assert.Equal(
            HttpStatusCode.OK,
            cartResponse.StatusCode);

        var cart = await cartResponse.Content
            .ReadFromJsonAsync<CartDto>();

        Assert.NotNull(cart);
        Assert.Empty(cart.Items);

        // Cancel order
        var cancelResponse = await SendAsync(
            HttpMethod.Post,
            $"/api/orders/my/{order.Id}/cancel",
            customerToken);

        Assert.True(cancelResponse.IsSuccessStatusCode);

        // Verify cancelled status
        var orderResponse = await SendAsync(
            HttpMethod.Get,
            $"/api/orders/my/{order.Id}",
            customerToken);

        Assert.Equal(
            HttpStatusCode.OK,
            orderResponse.StatusCode);

        var cancelledOrder = await orderResponse.Content
            .ReadFromJsonAsync<OrderDto>();

        Assert.NotNull(cancelledOrder);
        Assert.Equal("Cancelled", cancelledOrder.Status);

        // Verify restored stock
        var restoredQuantity = await GetStockAsync(
            productId,
            adminToken);

        Assert.Equal(
            initialQuantity,
            restoredQuantity);
    }

    [Fact]
    public async Task CreateOrder_EmptyCart_ReturnsBadRequest()
    {
        var token = await AuthenticationHelper.GetTokenAsync(
            _client,
            TestUsers.Customer.Email);

        var clearResponse = await SendAsync(
            HttpMethod.Delete,
            "/api/cart",
            token);

        Assert.True(clearResponse.IsSuccessStatusCode);

        var response = await SendAsync(
            HttpMethod.Post,
            "/api/orders",
            token,
            new CreateOrderRequest
            {
                DeliveryMethodId = 2,
                RecipientName = "Integration Customer",
                RecipientPhone = "+995555123456",
                ShippingCity = "Tbilisi",
                ShippingAddress = "Test Street 10"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    private async Task<int> GetStockAsync(
        int productId,
        string token)
    {
        var response = await SendAsync(
            HttpMethod.Get,
            $"/api/inventories/{productId}",
            token);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var inventory = await response.Content
            .ReadFromJsonAsync<InventoryDto>();

        Assert.NotNull(inventory);

        return inventory.Quantity;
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