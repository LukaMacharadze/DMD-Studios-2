
using DmdStudios.Application.DTOs.Promotions;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/promotions")]
[Authorize]
public class PromotionsController : ControllerBase
{
    private readonly IPromotionService _promotionService;
    private readonly IProductDiscountService _discountService;

    public PromotionsController(
        IPromotionService promotionService,
        IProductDiscountService discountService)
    {
        _promotionService = promotionService;
        _discountService = discountService;
    }

    // PUBLIC ENDPOINTS

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] PromotionQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.GetAllAsync(
            query, false, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.GetByIdAsync(
            id, false, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}/products")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProducts(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.GetProductsAsync(
            id, false, cancellationToken);

        return Ok(result);
    }

    // ADMIN AND MANAGER ENDPOINTS

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllAdmin(
        [FromQuery] PromotionQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.GetAllAsync(
            query, true, cancellationToken);

        return Ok(result);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByIdAdmin(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.GetByIdAsync(
            id, true, cancellationToken);

        return Ok(result);
    }

    [HttpGet("admin/{id:int}/products")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetProductsAdmin(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.GetProductsAsync(
            id, true, cancellationToken);

        return Ok(result);
    }

    [HttpGet("admin/product/{productId:int}/discount")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetProductDiscount(
        int productId,
        CancellationToken cancellationToken)
    {
        var result = await _discountService.GetDiscountAsync(
            productId, cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePromotionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.CreateAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdatePromotionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.UpdateAsync(
            id, request, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{id:int}/products")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AddProduct(
        int id,
        [FromBody] AddPromotionProductRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _promotionService.AddProductAsync(
            id, request, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{id:int}/products/{productId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> RemoveProduct(
        int id,
        int productId,
        CancellationToken cancellationToken)
    {
        await _promotionService.RemoveProductAsync(
            id, productId, cancellationToken);

        return NoContent();
    }

    // ADMIN ONLY

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _promotionService.DeleteAsync(
            id, cancellationToken);

        return NoContent();
    }
}
