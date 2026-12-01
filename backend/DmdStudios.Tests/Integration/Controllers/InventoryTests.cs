using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DmdStudios.Application.DTOs.Inventories;
using DmdStudios.Tests.Fixtures;
using DmdStudios.Tests.Helpers;

namespace DmdStudios.Tests.Integration.Controllers;

[Collection("Integration Tests")]
public class InventoryTests
{
    private readonly HttpClient _client;

    public InventoryTests(IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task StockInAndStockOut_UpdateQuantityCorrectly()
    {
        var token = await AuthenticationHelper.GetTokenAsync(
            _client,
            TestUsers.Admin.Email);

        const int productId = 1;

        var initialInventory = await GetInventoryAsync(
            productId,
            token);

        var initialQuantity = initialInventory.Quantity;

        // Stock in
        var stockInResponse = await SendAsync(
            HttpMethod.Post,
            $"/api/inventories/{productId}/stock-in",
            token,
            new StockInRequest
            {
                Quantity = 5,
                Reason = "Integration test stock in"
            });

        Assert.True(stockInResponse.IsSuccessStatusCode);

        var inventory = await GetInventoryAsync(
            productId,
            token);

        Assert.Equal(
            initialQuantity + 5,
            inventory.Quantity);

        // Stock out
        var stockOutResponse = await SendAsync(
            HttpMethod.Post,
            $"/api/inventories/{productId}/stock-out",
            token,
            new StockOutRequest
            {
                Quantity = 5,
                Reason = "Integration test stock out"
            });

        Assert.True(stockOutResponse.IsSuccessStatusCode);

        inventory = await GetInventoryAsync(
            productId,
            token);

        Assert.Equal(
            initialQuantity,
            inventory.Quantity);
    }

    [Fact]
    public async Task StockOut_InsufficientStock_ReturnsConflict()
    {
        var token = await AuthenticationHelper.GetTokenAsync(
            _client,
            TestUsers.Admin.Email);

        const int productId = 1;

        var initialInventory = await GetInventoryAsync(
            productId,
            token);

        var response = await SendAsync(
            HttpMethod.Post,
            $"/api/inventories/{productId}/stock-out",
            token,
            new StockOutRequest
            {
                Quantity = initialInventory.Quantity + 1,
                Reason = "Insufficient stock test"
            });

        Assert.Equal(
            HttpStatusCode.Conflict,
            response.StatusCode);

        var inventory = await GetInventoryAsync(
            productId,
            token);

        Assert.Equal(
            initialInventory.Quantity,
            inventory.Quantity);
    }

    [Fact]
    public async Task StockIn_InvalidQuantity_ReturnsBadRequest()
    {
        var token = await AuthenticationHelper.GetTokenAsync(
            _client,
            TestUsers.Admin.Email);

        var response = await SendAsync(
            HttpMethod.Post,
            "/api/inventories/1/stock-in",
            token,
            new StockInRequest
            {
                Quantity = 0,
                Reason = "Invalid quantity test"
            });

        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    private async Task<InventoryDto> GetInventoryAsync(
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

        return inventory;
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