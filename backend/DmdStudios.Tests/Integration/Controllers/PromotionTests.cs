using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Carts;
using DmdStudios.Application.DTOs.Orders;
using DmdStudios.Application.DTOs.Products;
using DmdStudios.Application.DTOs.Promotions;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Controllers;

[Collection("Integration Tests")]
public class PromotionTests
{
    private readonly HttpClient _client;

    public PromotionTests(IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task PromotionLifecycle_AppliesDiscountCorrectly()
    {
        var adminToken =
            await AuthenticationHelper.GetTokenAsync(
                _client,
                TestUsers.Admin.Email);

        var customerToken =
            await AuthenticationHelper.GetTokenAsync(
                _client,
                TestUsers.Customer.Email);

        const int productId = 1;

        // Create promotion
        var createResponse = await SendAsync(
            HttpMethod.Post,
            "/api/promotions",
            adminToken,
            new CreatePromotionRequest
            {
                Name = "Integration Test Sale",
                Description = "Test promotion",
                DiscountPercentage = 20m,
                StartDate = DateTime.UtcNow.AddDays(-1),
                EndDate = DateTime.UtcNow.AddDays(1),
                IsActive = true
            });

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var promotion = await createResponse.Content
            .ReadFromJsonAsync<PromotionDto>();

        Assert.NotNull(promotion);

        // Add product to promotion
        var linkResponse = await SendAsync(
            HttpMethod.Post,
            $"/api/promotions/{promotion.Id}/products",
            adminToken,
            new AddPromotionProductRequest
            {
                ProductId = productId
            });

        Assert.True(linkResponse.IsSuccessStatusCode);

        // Verify product discount
        var productResponse = await _client.GetAsync(
            $"/api/products/{productId}");

        Assert.Equal(
            HttpStatusCode.OK,
            productResponse.StatusCode);

        var product = await productResponse.Content
            .ReadFromJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.True(product.HasDiscount);
        Assert.Equal(1499m, product.Price);
        Assert.Equal(20m, product.DiscountPercentage);
        Assert.Equal(299.80m, product.DiscountAmount);
        Assert.Equal(1199.20m, product.FinalPrice);

        // Clear cart
        var clearResponse = await SendAsync(
            HttpMethod.Delete,
            "/api/cart",
            customerToken);

        Assert.True(clearResponse.IsSuccessStatusCode);

        // Add discounted product to cart
        var cartResponse = await SendAsync(
            HttpMethod.Post,
            "/api/cart/items",
            customerToken,
            new AddCartItemRequest
            {
                ProductId = productId,
                Quantity = 2
            });

        Assert.True(cartResponse.IsSuccessStatusCode);

        var cart = await cartResponse.Content
            .ReadFromJsonAsync<CartDto>();

        Assert.NotNull(cart);
        Assert.Equal(2998m, cart.Subtotal);
        Assert.Equal(599.60m, cart.DiscountAmount);
        Assert.Equal(2398.40m, cart.TotalAmount);

        // Create discounted order
        var orderResponse = await SendAsync(
            HttpMethod.Post,
            "/api/orders",
            customerToken,
            new CreateOrderRequest
            {
                DeliveryMethodId = 2,
                RecipientName = "Integration Customer",
                RecipientPhone = "+995555123456",
                ShippingCity = "Tbilisi",
                ShippingAddress = "Test Street 10"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            orderResponse.StatusCode);

        var order = await orderResponse.Content
            .ReadFromJsonAsync<OrderDto>();

        Assert.NotNull(order);
        Assert.Equal(2998m, order.Subtotal);
        Assert.Equal(599.60m, order.DiscountAmount);
        Assert.Equal(30m, order.DeliveryFee);
        Assert.Equal(2428.40m, order.TotalAmount);

        // Delete promotion
        var deleteResponse = await SendAsync(
            HttpMethod.Delete,
            $"/api/promotions/{promotion.Id}",
            adminToken);

        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode);

        // Verify original product price restored
        productResponse = await _client.GetAsync(
            $"/api/products/{productId}");

        Assert.Equal(
            HttpStatusCode.OK,
            productResponse.StatusCode);

        product = await productResponse.Content
            .ReadFromJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.False(product.HasDiscount);
        Assert.Equal(1499m, product.FinalPrice);

        // Verify historical order price is unchanged
        var savedOrderResponse = await SendAsync(
            HttpMethod.Get,
            $"/api/orders/my/{order.Id}",
            customerToken);

        Assert.Equal(
            HttpStatusCode.OK,
            savedOrderResponse.StatusCode);

        var savedOrder = await savedOrderResponse.Content
            .ReadFromJsonAsync<OrderDto>();

        Assert.NotNull(savedOrder);
        Assert.Equal(599.60m, savedOrder.DiscountAmount);
        Assert.Equal(2428.40m, savedOrder.TotalAmount);

        // Cancel order to restore inventory
        var cancelResponse = await SendAsync(
            HttpMethod.Post,
            $"/api/orders/my/{order.Id}/cancel",
            customerToken);

        Assert.True(cancelResponse.IsSuccessStatusCode);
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