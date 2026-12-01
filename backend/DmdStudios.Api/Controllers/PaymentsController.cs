
using System.Security.Claims;
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Payments;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Create(
        [FromBody] CreatePaymentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.CreateAsync(
            GetCurrentUserId(),
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetMyPaymentByOrderId),
            new { orderId = result.OrderId },
            result);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyPayments(
        [FromQuery] PaymentQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetMyPaymentsAsync(
            GetCurrentUserId(),
            query,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("my/order/{orderId:int}")]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> GetMyPaymentByOrderId(
        int orderId,
        CancellationToken cancellationToken)
    {
        var result =
            await _paymentService.GetMyPaymentByOrderIdAsync(
                GetCurrentUserId(),
                orderId,
                cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaymentQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetAllAsync(
            query,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("order/{orderId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByOrderId(
        int orderId,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetByOrderIdAsync(
            orderId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdatePaymentStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.UpdateStatusAsync(
            id,
            GetCurrentUserId(),
            request,
            cancellationToken);

        return Ok(result);
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue("sub");

        if (!Guid.TryParse(userId, out var id) ||
            id == Guid.Empty)
        {
            throw new UnauthorizedException(
                "Invalid user ID.");
        }

        return id;
    }
}
