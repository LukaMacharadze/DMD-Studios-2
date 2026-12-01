using DmdStudios.Application.DTOs.Materials;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/materials")]
public class MaterialsController : ControllerBase
{
    private readonly IMaterialService _materialService;

    public MaterialsController(IMaterialService materialService)
    {
        _materialService = materialService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var materials = await _materialService.GetAllAsync(
            false,
            cancellationToken);

        return Ok(materials);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var material = await _materialService.GetByIdAsync(
            id,
            false,
            cancellationToken);

        return Ok(material);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllAdmin(
        CancellationToken cancellationToken)
    {
        var materials = await _materialService.GetAllAsync(
            true,
            cancellationToken);

        return Ok(materials);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByIdAdmin(
        int id,
        CancellationToken cancellationToken)
    {
        var material = await _materialService.GetByIdAsync(
            id,
            true,
            cancellationToken);

        return Ok(material);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create(
        [FromBody] CreateMaterialRequest request,
        CancellationToken cancellationToken)
    {
        var material = await _materialService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new { id = material.Id },
            material);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateMaterialRequest request,
        CancellationToken cancellationToken)
    {
        var material = await _materialService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(material);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _materialService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}