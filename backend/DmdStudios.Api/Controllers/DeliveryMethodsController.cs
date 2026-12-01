using DmdStudios.Application.DTOs.DeliveryMethods;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/delivery-methods")]
public class DeliveryMethodsController : ControllerBase
{
    private readonly IDeliveryMethodService _deliveryMethodService;

    public DeliveryMethodsController(
        IDeliveryMethodService deliveryMethodService)
    {
        _deliveryMethodService = deliveryMethodService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _deliveryMethodService.GetAllAsync(
            includeInactive: false,
            cancellationToken: cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _deliveryMethodService.GetByIdAsync(
            id,
            includeInactive: false,
            cancellationToken: cancellationToken);

        return Ok(result);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllAdmin(
        CancellationToken cancellationToken)
    {
        var result = await _deliveryMethodService.GetAllAsync(
            includeInactive: true,
            cancellationToken: cancellationToken);

        return Ok(result);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByIdAdmin(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _deliveryMethodService.GetByIdAsync(
            id,
            includeInactive: true,
            cancellationToken: cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create(
        [FromBody] CreateDeliveryMethodRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _deliveryMethodService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateDeliveryMethodRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _deliveryMethodService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _deliveryMethodService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}