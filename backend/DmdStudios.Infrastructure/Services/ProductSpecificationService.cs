
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.ProductSpecifications;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class ProductSpecificationService
    : IProductSpecificationService
{
    private readonly ApplicationDbContext _context;

    private readonly IValidator<CreateProductSpecificationRequest>
        _createValidator;

    private readonly IValidator<UpdateProductSpecificationRequest>
        _updateValidator;

    public ProductSpecificationService(
        ApplicationDbContext context,
        IValidator<CreateProductSpecificationRequest> createValidator,
        IValidator<UpdateProductSpecificationRequest> updateValidator)
    {
        _context = context;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<ProductSpecificationDto>> GetAllAsync(
        int productId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await EnsureProductExistsAsync(
            productId,
            includeInactive,
            cancellationToken);

        return await _context.ProductSpecifications
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Id)
            .Select(x => new ProductSpecificationDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                Name = x.Name,
                Value = x.Value,
                Unit = x.Unit,
                SortOrder = x.SortOrder
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductSpecificationDto> GetByIdAsync(
        int productId,
        int specificationId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await EnsureProductExistsAsync(
            productId,
            includeInactive,
            cancellationToken);

        var specification = await _context.ProductSpecifications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ProductId == productId
                    && x.Id == specificationId,
                cancellationToken);

        if (specification is null)
        {
            throw new NotFoundException(
                "Product specification", specificationId);
        }

        return MapToDto(specification);
    }

    public async Task<ProductSpecificationDto> CreateAsync(
        int productId,
        CreateProductSpecificationRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var name = request.Name.Trim();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockProductAsync(
            productId,
            cancellationToken);

        await EnsureUniqueNameAsync(
            productId,
            name,
            null,
            cancellationToken);

        var specification = new ProductSpecification
        {
            ProductId = productId,
            Name = name,
            Value = request.Value.Trim(),
            Unit = NormalizeOptionalText(request.Unit),
            SortOrder = request.SortOrder
        };

        _context.ProductSpecifications.Add(specification);

        await _context.SaveChangesAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);

        return MapToDto(specification);
    }

    public async Task<ProductSpecificationDto> UpdateAsync(
        int productId,
        int specificationId,
        UpdateProductSpecificationRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var name = request.Name.Trim();

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockProductAsync(
            productId,
            cancellationToken);

        var specification = await GetTrackedSpecificationAsync(
            productId,
            specificationId,
            cancellationToken);

        await EnsureUniqueNameAsync(
            productId,
            name,
            specificationId,
            cancellationToken);

        specification.Name = name;
        specification.Value = request.Value.Trim();
        specification.Unit = NormalizeOptionalText(request.Unit);
        specification.SortOrder = request.SortOrder;

        await _context.SaveChangesAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);

        return MapToDto(specification);
    }

    public async Task DeleteAsync(
        int productId,
        int specificationId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockProductAsync(
            productId,
            cancellationToken);

        var specification = await GetTrackedSpecificationAsync(
            productId,
            specificationId,
            cancellationToken);

        _context.ProductSpecifications.Remove(specification);

        await _context.SaveChangesAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);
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

    private async Task<ProductSpecification>
        GetTrackedSpecificationAsync(
            int productId,
            int specificationId,
            CancellationToken cancellationToken)
    {
        var specification = await _context.ProductSpecifications
            .FirstOrDefaultAsync(
                x => x.ProductId == productId
                    && x.Id == specificationId,
                cancellationToken);

        if (specification is null)
        {
            throw new NotFoundException(
                "Product specification", specificationId);
        }

        return specification;
    }

    private async Task EnsureUniqueNameAsync(
        int productId,
        string name,
        int? excludedSpecificationId,
        CancellationToken cancellationToken)
    {
        var query = _context.ProductSpecifications
            .AsNoTracking()
            .Where(x => x.ProductId == productId);

        if (excludedSpecificationId.HasValue)
        {
            query = query.Where(
                x => x.Id != excludedSpecificationId.Value);
        }

        var normalizedName = name.ToLowerInvariant();

        var exists = await query.AnyAsync(
            x => x.Name.ToLower() == normalizedName,
            cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                $"Specification '{name}' already exists " +
                "for this product.");
        }
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static ProductSpecificationDto MapToDto(
        ProductSpecification specification)
    {
        return new ProductSpecificationDto
        {
            Id = specification.Id,
            ProductId = specification.ProductId,
            Name = specification.Name,
            Value = specification.Value,
            Unit = specification.Unit,
            SortOrder = specification.SortOrder
        };
    }
}
