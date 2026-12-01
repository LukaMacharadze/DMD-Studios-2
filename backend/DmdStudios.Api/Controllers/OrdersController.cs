
using System.IdentityModel.Tokens.Jwt;
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Orders;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // CUSTOMER ENDPOINTS

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.CreateAsync(
            GetCurrentUserId(),
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetMyOrderById),
            new { orderId = order.Id },
            order);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyOrders(
        [FromQuery] OrderQueryParams query,
        CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetMyOrdersAsync(
            GetCurrentUserId(),
            query,
            cancellationToken);

        return Ok(orders);
    }

    [HttpGet("my/{orderId:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyOrderById(
        int orderId,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.GetMyOrderByIdAsync(
            GetCurrentUserId(),
            orderId,
            cancellationToken);

        return Ok(order);
    }

    [HttpPost("my/{orderId:int}/cancel")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> CancelMyOrder(
        int orderId,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.CancelMyOrderAsync(
            GetCurrentUserId(),
            orderId,
            cancellationToken);

        return Ok(order);
    }

    // ADMIN ENDPOINTS

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllOrders(
        [FromQuery] OrderQueryParams query,
        CancellationToken cancellationToken)
    {
        var orders = await _orderService.GetAllAsync(
            query,
            cancellationToken);

        return Ok(orders);
    }

    [HttpGet("{orderId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetOrderById(
        int orderId,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.GetByIdAsync(
            orderId,
            cancellationToken);

        return Ok(order);
    }

    [HttpPatch("{orderId:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrderStatus(
        int orderId,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        var order = await _orderService.UpdateStatusAsync(
            orderId,
            GetCurrentUserId(),
            request,
            cancellationToken);

        return Ok(order);
    }

    private Guid GetCurrentUserId()
    {
        var userId = User
            .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!Guid.TryParse(userId, out var parsedUserId) ||
            parsedUserId == Guid.Empty)
        {
            throw new UnauthorizedException(
                "Invalid user identity.");
        }

        return parsedUserId;
    }
}
