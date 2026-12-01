
using DmdStudios.Application.DTOs.ProductSpecifications;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/products/{productId:int}/specifications")]
public class ProductSpecificationsController : ControllerBase
{
    private readonly IProductSpecificationService
        _productSpecificationService;

    public ProductSpecificationsController(
        IProductSpecificationService productSpecificationService)
    {
        _productSpecificationService = productSpecificationService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        int productId,
        CancellationToken cancellationToken)
    {
        var specifications =
            await _productSpecificationService.GetAllAsync(
                productId,
                false,
                cancellationToken);

        return Ok(specifications);
    }

    [HttpGet("{specificationId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        int productId,
        int specificationId,
        CancellationToken cancellationToken)
    {
        var specification =
            await _productSpecificationService.GetByIdAsync(
                productId,
                specificationId,
                false,
                cancellationToken);

        return Ok(specification);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllAdmin(
        int productId,
        CancellationToken cancellationToken)
    {
        var specifications =
            await _productSpecificationService.GetAllAsync(
                productId,
                true,
                cancellationToken);

        return Ok(specifications);
    }

    [HttpGet("admin/{specificationId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByIdAdmin(
        int productId,
        int specificationId,
        CancellationToken cancellationToken)
    {
        var specification =
            await _productSpecificationService.GetByIdAsync(
                productId,
                specificationId,
                true,
                cancellationToken);

        return Ok(specification);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create(
        int productId,
        [FromBody] CreateProductSpecificationRequest request,
        CancellationToken cancellationToken)
    {
        var specification =
            await _productSpecificationService.CreateAsync(
                productId,
                request,
                cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new
            {
                productId,
                specificationId = specification.Id
            },
            specification);
    }

    [HttpPut("{specificationId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(
        int productId,
        int specificationId,
        [FromBody] UpdateProductSpecificationRequest request,
        CancellationToken cancellationToken)
    {
        var specification =
            await _productSpecificationService.UpdateAsync(
                productId,
                specificationId,
                request,
                cancellationToken);

        return Ok(specification);
    }

    [HttpDelete("{specificationId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(
        int productId,
        int specificationId,
        CancellationToken cancellationToken)
    {
        await _productSpecificationService.DeleteAsync(
            productId,
            specificationId,
            cancellationToken);

        return NoContent();
    }
}
