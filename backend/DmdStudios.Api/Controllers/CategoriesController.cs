using DmdStudios.Application.DTOs.Categories;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(
            false, cancellationToken);

        return Ok(categories);
    }

    [HttpGet("tree")]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CategoryTreeDto>>> GetTree(
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetTreeAsync(
            false, cancellationToken);

        return Ok(categories);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoryDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(
            id, false, cancellationToken);

        return Ok(category);
    }

    [HttpGet("slug/{slug}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoryDto>> GetBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetBySlugAsync(
            slug, cancellationToken);

        return Ok(category);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAllAdmin(
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(
            true, cancellationToken);

        return Ok(categories);
    }

    [HttpGet("admin/tree")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<IReadOnlyList<CategoryTreeDto>>> GetTreeAdmin(
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetTreeAsync(
            true, cancellationToken);

        return Ok(categories);
    }

    [HttpGet("admin/{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<CategoryDto>> GetByIdAdmin(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await _categoryService.GetByIdAsync(
            id, true, cancellationToken);

        return Ok(category);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<CategoryDto>> Create(
        [FromBody] CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await _categoryService.CreateAsync(
            request, cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new { id = category.Id },
            category);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<CategoryDto>> Update(
        int id,
        [FromBody] UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await _categoryService.UpdateAsync(
            id, request, cancellationToken);

        return Ok(category);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await _categoryService.DeleteAsync(
            id, cancellationToken);

        return NoContent();
    }
}