
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.ProductImages;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/products/{productId:int}/images")]
public class ProductImagesController : ControllerBase
{
    private readonly IProductImageService _productImageService;

    public ProductImagesController(
        IProductImageService productImageService)
    {
        _productImageService = productImageService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        int productId,
        CancellationToken cancellationToken)
    {
        var images = await _productImageService.GetAllAsync(
            productId,
            false,
            cancellationToken);

        return Ok(images);
    }

    [HttpGet("{imageId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        int productId,
        int imageId,
        CancellationToken cancellationToken)
    {
        var image = await _productImageService.GetByIdAsync(
            productId,
            imageId,
            false,
            cancellationToken);

        return Ok(image);
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllAdmin(
        int productId,
        CancellationToken cancellationToken)
    {
        var images = await _productImageService.GetAllAsync(
            productId,
            true,
            cancellationToken);

        return Ok(images);
    }

    [HttpGet("admin/{imageId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetByIdAdmin(
        int productId,
        int imageId,
        CancellationToken cancellationToken)
    {
        var image = await _productImageService.GetByIdAsync(
            productId,
            imageId,
            true,
            cancellationToken);

        return Ok(image);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(
        MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    public async Task<IActionResult> Upload(
        int productId,
        IFormFile file,
        [FromForm] UploadProductImageRequest request,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            throw new BadRequestException(
                "Image file is required.");
        }

        await using var stream = file.OpenReadStream();

        var image = await _productImageService.UploadAsync(
            productId,
            stream,
            file.FileName,
            file.ContentType,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetByIdAdmin),
            new
            {
                productId,
                imageId = image.Id
            },
            image);
    }

    [HttpPut("{imageId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(
        int productId,
        int imageId,
        [FromBody] UpdateProductImageRequest request,
        CancellationToken cancellationToken)
    {
        var image = await _productImageService.UpdateAsync(
            productId,
            imageId,
            request,
            cancellationToken);

        return Ok(image);
    }

    [HttpPatch("{imageId:int}/primary")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> SetPrimary(
        int productId,
        int imageId,
        CancellationToken cancellationToken)
    {
        var image = await _productImageService.SetPrimaryAsync(
            productId,
            imageId,
            cancellationToken);

        return Ok(image);
    }

    [HttpDelete("{imageId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(
        int productId,
        int imageId,
        CancellationToken cancellationToken)
    {
        await _productImageService.DeleteAsync(
            productId,
            imageId,
            cancellationToken);

        return NoContent();
    }
}
