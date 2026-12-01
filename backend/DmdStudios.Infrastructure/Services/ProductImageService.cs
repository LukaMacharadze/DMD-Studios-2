
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.ProductImages;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DmdStudios.Infrastructure.Services;

public class ProductImageService : IProductImageService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;
    private readonly IValidator<UploadProductImageRequest> _uploadValidator;
    private readonly IValidator<UpdateProductImageRequest> _updateValidator;
    private readonly ILogger<ProductImageService> _logger;

    public ProductImageService(
        ApplicationDbContext context,
        IFileStorageService fileStorageService,
        IValidator<UploadProductImageRequest> uploadValidator,
        IValidator<UpdateProductImageRequest> updateValidator,
        ILogger<ProductImageService> logger)
    {
        _context = context;
        _fileStorageService = fileStorageService;
        _uploadValidator = uploadValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<IReadOnlyList<ProductImageDto>> GetAllAsync(
        int productId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await EnsureProductExistsAsync(
            productId,
            includeInactive,
            cancellationToken);

        return await _context.ProductImages
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.IsPrimary)
            .ThenBy(x => x.SortOrder)
            .ThenBy(x => x.Id)
            .Select(x => new ProductImageDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ImageUrl = x.ImageUrl,
                AltText = x.AltText,
                IsPrimary = x.IsPrimary,
                SortOrder = x.SortOrder
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductImageDto> GetByIdAsync(
        int productId,
        int imageId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await EnsureProductExistsAsync(
            productId,
            includeInactive,
            cancellationToken);

        var image = await _context.ProductImages
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ProductId == productId
                    && x.Id == imageId,
                cancellationToken);

        if (image is null)
        {
            throw new NotFoundException(
                "Product image", imageId);
        }

        return MapToDto(image);
    }

    public async Task<ProductImageDto> UploadAsync(
        int productId,
        Stream fileStream,
        string fileName,
        string contentType,
        UploadProductImageRequest request,
        CancellationToken cancellationToken = default)
    {
        await _uploadValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        await EnsureProductExistsAsync(
            productId,
            true,
            cancellationToken);

        var imageUrl = await _fileStorageService.SaveImageAsync(
            fileStream,
            fileName,
            contentType,
            cancellationToken);

        var commitStarted = false;

        try
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    cancellationToken);

            await LockProductAsync(
                productId,
                cancellationToken);

            var hasImages = await _context.ProductImages
                .AnyAsync(
                    x => x.ProductId == productId,
                    cancellationToken);

            var isPrimary = request.IsPrimary || !hasImages;

            if (isPrimary)
            {
                await ClearPrimaryAsync(
                    productId,
                    cancellationToken);
            }

            var image = new ProductImage
            {
                ProductId = productId,
                ImageUrl = imageUrl,
                AltText = NormalizeOptionalText(request.AltText),
                IsPrimary = isPrimary,
                SortOrder = request.SortOrder
            };

            _context.ProductImages.Add(image);

            await _context.SaveChangesAsync(
                cancellationToken);

            commitStarted = true;

            await transaction.CommitAsync(
                cancellationToken);

            return MapToDto(image);
        }
        catch
        {
            if (!commitStarted)
            {
                await TryDeleteFileAsync(imageUrl);
            }
            else
            {
                _logger.LogWarning(
                    "Image transaction commit outcome is uncertain. " +
                    "File retained: {ImageUrl}",
                    imageUrl);
            }

            throw;
        }
    }

    public async Task<ProductImageDto> UpdateAsync(
        int productId,
        int imageId,
        UpdateProductImageRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockProductAsync(
            productId,
            cancellationToken);

        var image = await GetTrackedImageAsync(
            productId,
            imageId,
            cancellationToken);

        if (request.IsPrimary && !image.IsPrimary)
        {
            await ClearPrimaryAsync(
                productId,
                cancellationToken);

            image.IsPrimary = true;
        }

        image.AltText =
            NormalizeOptionalText(request.AltText);

        image.SortOrder = request.SortOrder;

        await _context.SaveChangesAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);

        return MapToDto(image);
    }

    public async Task<ProductImageDto> SetPrimaryAsync(
        int productId,
        int imageId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockProductAsync(
            productId,
            cancellationToken);

        var image = await GetTrackedImageAsync(
            productId,
            imageId,
            cancellationToken);

        if (!image.IsPrimary)
        {
            await ClearPrimaryAsync(
                productId,
                cancellationToken);

            image.IsPrimary = true;

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        await transaction.CommitAsync(
            cancellationToken);

        return MapToDto(image);
    }

    public async Task DeleteAsync(
        int productId,
        int imageId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockProductAsync(
            productId,
            cancellationToken);

        var image = await GetTrackedImageAsync(
            productId,
            imageId,
            cancellationToken);

        var imageUrl = image.ImageUrl;
        var wasPrimary = image.IsPrimary;

        _context.ProductImages.Remove(image);

        await _context.SaveChangesAsync(
            cancellationToken);

        if (wasPrimary)
        {
            var replacement = await _context.ProductImages
                .Where(x => x.ProductId == productId)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (replacement is not null)
            {
                replacement.IsPrimary = true;

                await _context.SaveChangesAsync(
                    cancellationToken);
            }
        }

        await transaction.CommitAsync(
            cancellationToken);

        await TryDeleteFileAsync(imageUrl);
    }

    private async Task EnsureProductExistsAsync(
        int productId,
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == productId,
                cancellationToken);

        if (product is null)
        {
            throw new NotFoundException(
                "Product", productId);
        }

        if (includeInactive)
            return;

        if (!product.IsActive)
        {
            throw new NotFoundException(
                "Product", productId);
        }

        int? categoryId = product.CategoryId;

        var visited = new HashSet<int>();

        while (categoryId.HasValue)
        {
            if (!visited.Add(categoryId.Value))
            {
                throw new NotFoundException(
                    "Product", productId);
            }

            var category = await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == categoryId.Value,
                    cancellationToken);

            if (category is null || !category.IsActive)
            {
                throw new NotFoundException(
                    "Product", productId);
            }

            categoryId = category.ParentId;
        }
    }

    private async Task LockProductAsync(
        int productId,
        CancellationToken cancellationToken)
    {
        var products = await _context.Products
            .FromSqlInterpolated(
                $"""
                SELECT * FROM "Products"
                WHERE "Id" = {productId}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        if (products.Count == 0)
        {
            throw new NotFoundException(
                "Product", productId);
        }
    }

    private async Task<ProductImage> GetTrackedImageAsync(
        int productId,
        int imageId,
        CancellationToken cancellationToken)
    {
        var image = await _context.ProductImages
            .FirstOrDefaultAsync(
                x => x.ProductId == productId
                    && x.Id == imageId,
                cancellationToken);

        if (image is null)
        {
            throw new NotFoundException(
                "Product image", imageId);
        }

        return image;
    }

    private async Task ClearPrimaryAsync(
        int productId,
        CancellationToken cancellationToken)
    {
        var primaryImages = await _context.ProductImages
            .Where(x => x.ProductId == productId
                && x.IsPrimary)
            .ToListAsync(cancellationToken);

        if (primaryImages.Count == 0)
            return;

        foreach (var image in primaryImages)
        {
            image.IsPrimary = false;
        }

        await _context.SaveChangesAsync(
            cancellationToken);
    }

    private async Task TryDeleteFileAsync(string imageUrl)
    {
        try
        {
            await _fileStorageService.DeleteImageAsync(
                imageUrl,
                CancellationToken.None);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to delete image file {ImageUrl}.",
                imageUrl);
        }
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static ProductImageDto MapToDto(
        ProductImage image)
    {
        return new ProductImageDto
        {
            Id = image.Id,
            ProductId = image.ProductId,
            ImageUrl = image.ImageUrl,
            AltText = image.AltText,
            IsPrimary = image.IsPrimary,
            SortOrder = image.SortOrder
        };
    }
}
