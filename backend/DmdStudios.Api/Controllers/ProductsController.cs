using DmdStudios.Application.DTOs.Products;
using DmdStudios.Application.DTOs.Inventories;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IInventoryService _inventoryService;

    public ProductsController(
        IProductService productService,
        IInventoryService inventoryService)
    {
        _productService = productService;
        _inventoryService = inventoryService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] ProductQueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(
            queryParams, false, cancellationToken);

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _productService.GetByIdAsync(
            id, false, cancellationToken);

        return Ok(product);
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var product = await _productService.GetBySlugAsync(
            slug, cancellationToken);

        return Ok(product);
    }

    // ========================================
    // Public Product Availability
    // ========================================

    [HttpGet("{productId:int}/availability")]
    [AllowAnonymous]
    [ProducesResponseType(
        typeof(ProductAvailabilityDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAvailability(
        int productId,
        CancellationToken cancellationToken)
    {
        var availability =
            await _inventoryService.GetProductAvailabilityAsync(
                productId,
                cancellationToken);

        return Ok(availability);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllAdmin(
        [FromQuery] ProductQueryParams queryParams,
        CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(
            queryParams, true, cancellationToken);

        return Ok(products);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByIdAdmin(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await _productService.GetByIdAsync(
            id, true, cancellationToken);

        return Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _productService.CreateAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new { id = product.Id },
            product);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _productService.UpdateAsync(
            id, request, cancellationToken);

        return Ok(product);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _productService.DeleteAsync(
            id, cancellationToken);

        return NoContent();
    }
}