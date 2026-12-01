using System.Net;
using System.Net.Http.Json;
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Products;
using DmdStudios.Tests.Fixtures;

namespace DmdStudios.Tests.Integration.Controllers;

[Collection("Integration Tests")]
public class ProductCatalogTests
{
    private readonly HttpClient _client;

    public ProductCatalogTests(
        IntegrationTestFixture fixture)
    {
        _client = fixture.Client;
    }

    [Fact]
    public async Task GetProducts_ReturnsProducts()
    {
        var response = await _client.GetAsync(
            "/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<PagedResult<ProductDto>>();

        Assert.NotNull(result);
        Assert.NotEmpty(result.Items);
        Assert.True(result.TotalCount >= 8);
        Assert.All(result.Items, product =>
            Assert.True(product.IsActive));
    }

    [Fact]
    public async Task GetProducts_WithPagination_ReturnsCorrectPage()
    {
        var response = await _client.GetAsync(
            "/api/products?pageNumber=1&pageSize=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<PagedResult<ProductDto>>();

        Assert.NotNull(result);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(2, result.Items.Count);
        Assert.True(result.HasNextPage);
    }

    [Fact]
    public async Task GetProducts_WithSearch_ReturnsMatchingProduct()
    {
        var response = await _client.GetAsync(
            "/api/products?search=Nordic%20Sofa");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<PagedResult<ProductDto>>();

        Assert.NotNull(result);
        Assert.Contains(result.Items, product =>
            product.SKU == "DMD-SOF-001");
    }

    [Fact]
    public async Task GetProductById_ExistingProduct_ReturnsProduct()
    {
        var response = await _client.GetAsync(
            "/api/products/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var product = await response.Content
            .ReadFromJsonAsync<ProductDto>();

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Nordic Sofa", product.Name);
        Assert.Equal(1499m, product.Price);
    }

    [Fact]
    public async Task GetProductById_NonExistingProduct_ReturnsNotFound()
    {
        var response = await _client.GetAsync(
            "/api/products/2147483647");

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }
}