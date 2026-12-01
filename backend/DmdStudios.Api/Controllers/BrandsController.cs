using DmdStudios.Application.DTOs.Brands;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/brands")]
public class BrandsController : ControllerBase
{
    private readonly IBrandService _brandService;

    public BrandsController(IBrandService brandService)
    {
        _brandService = brandService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var brands = await _brandService.GetAllAsync(
            false,
            cancellationToken);

        return Ok(brands);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<BrandDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var brand = await _brandService.GetByIdAsync(
            id,
            false,
            cancellationToken);

        return Ok(brand);
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<BrandDto>> GetBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var brand = await _brandService.GetBySlugAsync(
            slug,
            cancellationToken);

        return Ok(brand);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllAdmin(
        CancellationToken cancellationToken)
    {
        var brands = await _brandService.GetAllAsync(
            true,
            cancellationToken);

        return Ok(brands);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<BrandDto>> GetByIdAdmin(
        int id,
        CancellationToken cancellationToken)
    {
        var brand = await _brandService.GetByIdAsync(
            id,
            true,
            cancellationToken);

        return Ok(brand);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<BrandDto>> Create(
        [FromBody] CreateBrandRequest request,
        CancellationToken cancellationToken)
    {
        var brand = await _brandService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new { id = brand.Id },
            brand);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<BrandDto>> Update(
        int id,
        [FromBody] UpdateBrandRequest request,
        CancellationToken cancellationToken)
    {
        var brand = await _brandService.UpdateAsync(
            id,
            request,
            cancellationToken);

        return Ok(brand);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _brandService.DeleteAsync(
            id,
            cancellationToken);

        return NoContent();
    }
}