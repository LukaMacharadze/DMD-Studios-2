using DmdStudios.Application.DTOs.Inventories;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/inventories")]
[Authorize(Roles = "Admin,Manager")]
public class InventoriesController : ControllerBase
{
    private readonly IInventoryService _inventoryService;

    public InventoriesController(
        IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] InventoryQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _inventoryService.GetAllAsync(
            query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{productId:int}")]
    public async Task<IActionResult> GetByProductId(
        int productId,
        CancellationToken cancellationToken)
    {
        var inventory = await _inventoryService.GetByProductIdAsync(
            productId, cancellationToken);

        return Ok(inventory);
    }

    [HttpPost("{productId:int}/stock-in")]
    public async Task<IActionResult> StockIn(
        int productId,
        [FromBody] StockInRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var inventory = await _inventoryService.StockInAsync(
            productId,
            request,
            userId.Value,
            cancellationToken);

        return Ok(inventory);
    }

    [HttpPost("{productId:int}/stock-out")]
    public async Task<IActionResult> StockOut(
        int productId,
        [FromBody] StockOutRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var inventory = await _inventoryService.StockOutAsync(
            productId,
            request,
            userId.Value,
            cancellationToken);

        return Ok(inventory);
    }

    [HttpPost("{productId:int}/adjustment")]
    public async Task<IActionResult> AdjustStock(
        int productId,
        [FromBody] StockAdjustmentRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        var inventory = await _inventoryService.AdjustStockAsync(
            productId,
            request,
            userId.Value,
            cancellationToken);

        return Ok(inventory);
    }

    [HttpPut("{productId:int}/minimum-stock")]
    public async Task<IActionResult> UpdateMinimumStock(
        int productId,
        [FromBody] UpdateMinimumStockRequest request,
        CancellationToken cancellationToken)
    {
        var inventory =
            await _inventoryService.UpdateMinimumStockAsync(
                productId,
                request,
                cancellationToken);

        return Ok(inventory);
    }

    [HttpGet("movements")]
    public async Task<IActionResult> GetMovements(
        [FromQuery] InventoryMovementQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _inventoryService.GetMovementsAsync(
            query, cancellationToken);

        return Ok(result);
    }

    private Guid? GetCurrentUserId()
    {
        var userId = User.FindFirst(
            JwtRegisteredClaimNames.Sub)?.Value;

        return Guid.TryParse(userId, out var id) &&
               id != Guid.Empty
            ? id
            : null;
    }
}