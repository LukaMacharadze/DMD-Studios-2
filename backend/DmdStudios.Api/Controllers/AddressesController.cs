using System.Security.Claims;
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Addresses;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/addresses")]
[Authorize(Roles = "Customer")]
public class AddressesController : ControllerBase
{
    private readonly IAddressService _addressService;

    public AddressesController(IAddressService addressService)
    {
        _addressService = addressService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await _addressService.GetAllAsync(
            GetCurrentUserId(),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _addressService.GetByIdAsync(
            GetCurrentUserId(),
            id,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("default")]
    public async Task<IActionResult> GetDefault(
        CancellationToken cancellationToken)
    {
        var result = await _addressService.GetDefaultAsync(
            GetCurrentUserId(),
            cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateAddressRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _addressService.CreateAsync(
            GetCurrentUserId(),
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateAddressRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _addressService.UpdateAsync(
            GetCurrentUserId(),
            id,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{id:int}/default")]
    public async Task<IActionResult> SetDefault(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _addressService.SetDefaultAsync(
            GetCurrentUserId(),
            id,
            cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _addressService.DeleteAsync(
            GetCurrentUserId(),
            id,
            cancellationToken);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue("sub");

        if (!Guid.TryParse(userId, out var id) ||
            id == Guid.Empty)
        {
            throw new UnauthorizedException(
                "Invalid user identifier.");
        }

        return id;
    }
}