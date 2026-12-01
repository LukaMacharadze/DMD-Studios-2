
using DmdStudios.Application.DTOs.Colors;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/colors")]
public class ColorsController : ControllerBase
{
    private readonly IColorService _colorService;

    public ColorsController(IColorService colorService)
    {
        _colorService = colorService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var colors = await _colorService.GetAllAsync(
            false,
            cancellationToken);

        return Ok(colors);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var color = await _colorService.GetByIdAsync(
            id,
            false,
            cancellationToken);

        return Ok(color);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllAdmin(
        CancellationToken cancellationToken)
    {
        var colors = await _colorService.GetAllAsync(
            true,
            cancellationToken);

        return Ok(colors);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByIdAdmin(
        int id,
        CancellationToken cancellationToken)
    {
        var color = await _colorService.GetByIdAsync(
            id,
            true,
            cancellationToken);

        return Ok(color);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create(
        [FromBody] CreateColorRequest request,
        CancellationToken cancellationToken)
    {
        var color = await _colorService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new { id = color.Id },
            color);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateColorRequest request,
        CancellationToken cancellationToken)
    {
        var color = await _colorService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(color);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _colorService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}
