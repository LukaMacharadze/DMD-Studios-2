using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Carts;
using DmdStudios.Application.DTOs.Orders;
using DmdStudios.Application.DTOs.Payments;
using DmdStudios.Application.DTOs.Inventories;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Controllers;

[Collection("Integration Tests")]
public class PaymentTests
{
    private readonly HttpClient _client;

    public PaymentTests(IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task PaymentLifecycle_UpdatesOrderAndInventory()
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

        var initialStock = await GetStockAsync(
            productId,
            adminToken);

        // Clear cart
        var clearResponse = await SendAsync(
            HttpMethod.Delete,
            "/api/cart",
            customerToken);

        Assert.True(clearResponse.IsSuccessStatusCode);

        // Add product
        var addResponse = await SendAsync(
            HttpMethod.Post,
            "/api/cart/items",
            customerToken,
            new AddCartItemRequest
            {
                ProductId = productId,
                Quantity = 1
            });

        Assert.True(addResponse.IsSuccessStatusCode);

        // Create order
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
        Assert.Equal("Pending", order.Status);
        Assert.Equal(1529m, order.TotalAmount);

        // Create payment
        var paymentResponse = await SendAsync(
            HttpMethod.Post,
            "/api/payments",
            customerToken,
            new CreatePaymentRequest
            {
                OrderId = order.Id,
                PaymentMethod = "TestOnlinePayment"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            paymentResponse.StatusCode);

        var payment = await paymentResponse.Content
            .ReadFromJsonAsync<PaymentDto>();

        Assert.NotNull(payment);
        Assert.Equal("Pending", payment.Status);
        Assert.Equal(order.TotalAmount, payment.Amount);
        Assert.Equal("GEL", payment.Currency);

        // Reject duplicate payment
        var duplicateResponse = await SendAsync(
            HttpMethod.Post,
            "/api/payments",
            customerToken,
            new CreatePaymentRequest
            {
                OrderId = order.Id,
                PaymentMethod = "TestOnlinePayment"
            });

        Assert.Equal(
            HttpStatusCode.Conflict,
            duplicateResponse.StatusCode);

        // Complete payment
        var completeResponse = await SendAsync(
            HttpMethod.Patch,
            $"/api/payments/{payment.Id}/status",
            adminToken,
            new UpdatePaymentStatusRequest
            {
                Status = "Completed",
                TransactionId = Guid.NewGuid().ToString()
            });

        Assert.Equal(
            HttpStatusCode.OK,
            completeResponse.StatusCode);

        var completedPayment = await completeResponse.Content
            .ReadFromJsonAsync<PaymentDto>();

        Assert.NotNull(completedPayment);
        Assert.Equal("Completed", completedPayment.Status);
        Assert.NotNull(completedPayment.PaidAt);

        // Verify paid order
        var paidOrder = await GetOrderAsync(
            order.Id,
            customerToken);

        Assert.Equal("Paid", paidOrder.Status);

        var stockAfterPayment = await GetStockAsync(
            productId,
            adminToken);

        Assert.Equal(initialStock - 1, stockAfterPayment);

        // Refund payment
        var refundResponse = await SendAsync(
            HttpMethod.Patch,
            $"/api/payments/{payment.Id}/status",
            adminToken,
            new UpdatePaymentStatusRequest
            {
                Status = "Refunded"
            });

        Assert.Equal(
            HttpStatusCode.OK,
            refundResponse.StatusCode);

        var refundedPayment = await refundResponse.Content
            .ReadFromJsonAsync<PaymentDto>();

        Assert.NotNull(refundedPayment);
        Assert.Equal("Refunded", refundedPayment.Status);

        // Verify cancelled order
        var cancelledOrder = await GetOrderAsync(
            order.Id,
            customerToken);

        Assert.Equal("Cancelled", cancelledOrder.Status);

        // Verify restored inventory
        var restoredStock = await GetStockAsync(
            productId,
            adminToken);

        Assert.Equal(initialStock, restoredStock);
    }

    private async Task<OrderDto> GetOrderAsync(
        int orderId,
        string token)
    {
        var response = await SendAsync(
            HttpMethod.Get,
            $"/api/orders/my/{orderId}",
            token);

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        var order = await response.Content
            .ReadFromJsonAsync<OrderDto>();

        Assert.NotNull(order);

        return order;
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