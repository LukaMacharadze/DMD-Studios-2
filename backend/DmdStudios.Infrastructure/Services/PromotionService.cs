
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Promotions;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DmdStudios.Infrastructure.Services;

public class PromotionService : IPromotionService
{
    private readonly ApplicationDbContext _context;

    private readonly IValidator<CreatePromotionRequest>
        _createValidator;

    private readonly IValidator<UpdatePromotionRequest>
        _updateValidator;

    private readonly IValidator<AddPromotionProductRequest>
        _addProductValidator;

    private readonly IValidator<PromotionQueryParams>
        _queryValidator;

    public PromotionService(
        ApplicationDbContext context,
        IValidator<CreatePromotionRequest> createValidator,
        IValidator<UpdatePromotionRequest> updateValidator,
        IValidator<AddPromotionProductRequest> addProductValidator,
        IValidator<PromotionQueryParams> queryValidator)
    {
        _context = context;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _addProductValidator = addProductValidator;
        _queryValidator = queryValidator;
    }

    // GET ALL PROMOTIONS

    public async Task<PagedResult<PromotionDto>> GetAllAsync(
        PromotionQueryParams query,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await _queryValidator.ValidateAndThrowAsync(
            query, cancellationToken);

        var now = DateTime.UtcNow;

        var promotions = _context.Promotions
            .AsNoTracking()
            .AsQueryable();

        if (!includeInactive)
        {
            promotions = promotions.Where(p =>
                p.IsActive &&
                p.StartDate <= now &&
                p.EndDate > now);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = $"%{query.Search.Trim()}%";

            promotions = promotions.Where(p =>
                EF.Functions.ILike(p.Name, search) ||
                (p.Description != null &&
                 EF.Functions.ILike(p.Description, search)));
        }

        if (query.IsActive.HasValue)
        {
            promotions = promotions.Where(p =>
                p.IsActive == query.IsActive.Value);
        }

        if (query.IsCurrentlyActive.HasValue)
        {
            if (query.IsCurrentlyActive.Value)
            {
                promotions = promotions.Where(p =>
                    p.IsActive &&
                    p.StartDate <= now &&
                    p.EndDate > now);
            }
            else
            {
                promotions = promotions.Where(p =>
                    !p.IsActive ||
                    p.StartDate > now ||
                    p.EndDate <= now);
            }
        }

        if (query.ProductId.HasValue)
        {
            promotions = promotions.Where(p =>
                _context.PromotionProducts.Any(pp =>
                    pp.PromotionId == p.Id &&
                    pp.ProductId == query.ProductId.Value));
        }

        if (query.MinDiscountPercentage.HasValue)
        {
            promotions = promotions.Where(p =>
                p.DiscountPercentage >=
                query.MinDiscountPercentage.Value);
        }

        if (query.MaxDiscountPercentage.HasValue)
        {
            promotions = promotions.Where(p =>
                p.DiscountPercentage <=
                query.MaxDiscountPercentage.Value);
        }

        if (query.FromDate.HasValue)
        {
            promotions = promotions.Where(p =>
                p.EndDate > query.FromDate.Value);
        }

        if (query.ToDate.HasValue)
        {
            promotions = promotions.Where(p =>
                p.StartDate <= query.ToDate.Value);
        }

        var totalCount = await promotions.CountAsync(
            cancellationToken);

        promotions = query.SortBy switch
        {
            "oldest" => promotions
                .OrderBy(p => p.CreatedAt)
                .ThenBy(p => p.Id),

            "discount_asc" => promotions
                .OrderBy(p => p.DiscountPercentage)
                .ThenBy(p => p.Id),

            "discount_desc" => promotions
                .OrderByDescending(p => p.DiscountPercentage)
                .ThenBy(p => p.Id),

            "start_date_asc" => promotions
                .OrderBy(p => p.StartDate)
                .ThenBy(p => p.Id),

            "start_date_desc" => promotions
                .OrderByDescending(p => p.StartDate)
                .ThenBy(p => p.Id),

            _ => promotions
                .OrderByDescending(p => p.CreatedAt)
                .ThenByDescending(p => p.Id)
        };

        var offset =
            ((long)query.PageNumber - 1) * query.PageSize;

        var items = new List<PromotionDto>();

        if (offset < totalCount)
        {
            items = await ProjectPromotions(promotions, now)
                .Skip((int)offset)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);
        }

        return new PagedResult<PromotionDto>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    // GET PROMOTION BY ID

    public async Task<PromotionDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var query = _context.Promotions
            .AsNoTracking()
            .Where(p => p.Id == id);

        if (!includeInactive)
        {
            query = query.Where(p =>
                p.IsActive &&
                p.StartDate <= now &&
                p.EndDate > now);
        }

        return await ProjectPromotions(query, now)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException("Promotion", id);
    }

    // CREATE PROMOTION

    public async Task<PromotionDto> CreateAsync(
        CreatePromotionRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        var promotion = new Promotion
        {
            Name = request.Name.Trim(),
            Description = NormalizeOptional(request.Description),
            DiscountPercentage = request.DiscountPercentage,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            BannerUrl = NormalizeOptional(request.BannerUrl),
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Promotions.Add(promotion);

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(
            promotion.Id, true, cancellationToken);
    }

    // UPDATE PROMOTION

    public async Task<PromotionDto> UpdateAsync(
        int id,
        UpdatePromotionRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        var promotion = await _context.Promotions
            .SingleOrDefaultAsync(
                p => p.Id == id,
                cancellationToken)
            ?? throw new NotFoundException("Promotion", id);

        promotion.Name = request.Name.Trim();
        promotion.Description =
            NormalizeOptional(request.Description);

        promotion.DiscountPercentage =
            request.DiscountPercentage;

        promotion.StartDate = request.StartDate;
        promotion.EndDate = request.EndDate;
        promotion.BannerUrl =
            NormalizeOptional(request.BannerUrl);

        promotion.IsActive = request.IsActive;
        promotion.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(
            id, true, cancellationToken);
    }

    // DELETE PROMOTION

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var promotion = await _context.Promotions
            .SingleOrDefaultAsync(
                p => p.Id == id,
                cancellationToken)
            ?? throw new NotFoundException("Promotion", id);

        _context.Promotions.Remove(promotion);

        await _context.SaveChangesAsync(cancellationToken);
    }

    // GET PROMOTION PRODUCTS

    public async Task<IReadOnlyList<PromotionProductDto>>
        GetProductsAsync(
            int promotionId,
            bool includeInactive = false,
            CancellationToken cancellationToken = default)
    {
        var promotion = await GetByIdAsync(
            promotionId,
            includeInactive,
            cancellationToken);

        var query =
            from pp in _context.PromotionProducts.AsNoTracking()
            join product in _context.Products.AsNoTracking()
                on pp.ProductId equals product.Id
            where pp.PromotionId == promotionId
            select new
            {
                pp.Id,
                pp.PromotionId,
                pp.ProductId,
                pp.CreatedAt,
                product.Name,
                product.Slug,
                product.SKU,
                product.Price,
                product.IsActive,
                product.CategoryId,

                ImageUrl = _context.ProductImages
                    .Where(image =>
                        image.ProductId == product.Id)
                    .OrderByDescending(image => image.IsPrimary)
                    .ThenBy(image => image.SortOrder)
                    .ThenBy(image => image.Id)
                    .Select(image => image.ImageUrl)
                    .FirstOrDefault()
            };

        var products = await query
            .OrderBy(p => p.Name)
            .ThenBy(p => p.ProductId)
            .ToListAsync(cancellationToken);

        var categories = await _context.Categories
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var result = new List<PromotionProductDto>();

        foreach (var product in products)
        {
            var isActive = product.IsActive &&
                IsCategoryChainActive(
                    product.CategoryId, categories);

            if (!includeInactive && !isActive)
            {
                continue;
            }

            var discountAmount =
                ProductDiscountService.CalculateDiscountAmount(
                    product.Price,
                    promotion.DiscountPercentage);

            result.Add(new PromotionProductDto
            {
                Id = product.Id,
                PromotionId = product.PromotionId,
                ProductId = product.ProductId,
                ProductName = product.Name,
                ProductSlug = product.Slug,
                ProductSku = product.SKU,
                ImageUrl = product.ImageUrl,
                OriginalPrice = product.Price,
                DiscountPercentage =
                    promotion.DiscountPercentage,
                DiscountAmount = discountAmount,
                DiscountedPrice =
                    product.Price - discountAmount,
                IsProductActive = isActive,
                AddedAt = product.CreatedAt
            });
        }

        return result;
    }

    // ADD PRODUCT TO PROMOTION

    public async Task<PromotionProductDto> AddProductAsync(
        int promotionId,
        AddPromotionProductRequest request,
        CancellationToken cancellationToken = default)
    {
        await _addProductValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var promotions = await _context.Promotions
            .FromSqlInterpolated(
                $"""
                SELECT * FROM "Promotions"
                WHERE "Id" = {promotionId}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        var promotion = promotions.SingleOrDefault()
            ?? throw new NotFoundException(
                "Promotion", promotionId);

        var product = await _context.Products
            .AsNoTracking()
            .SingleOrDefaultAsync(
                p => p.Id == request.ProductId,
                cancellationToken)
            ?? throw new NotFoundException(
                "Product", request.ProductId);

        var categories = await _context.Categories
            .AsNoTracking()
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        if (!product.IsActive ||
            !IsCategoryChainActive(
                product.CategoryId, categories))
        {
            throw new BadRequestException(
                "Inactive products cannot be added to promotions.");
        }

        var alreadyExists =
            await _context.PromotionProducts.AnyAsync(
                pp => pp.PromotionId == promotionId &&
                      pp.ProductId == request.ProductId,
                cancellationToken);

        if (alreadyExists)
        {
            throw new ConflictException(
                "Product is already assigned to this promotion.");
        }

        var promotionProduct = new PromotionProduct
        {
            PromotionId = promotionId,
            ProductId = request.ProductId,
            CreatedAt = DateTime.UtcNow
        };

        _context.PromotionProducts.Add(promotionProduct);

        promotion.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                  pg.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new ConflictException(
                "Product is already assigned to this promotion.");
        }

        var products = await GetProductsAsync(
            promotionId,
            true,
            cancellationToken);

        var result = products.Single(
            p => p.ProductId == request.ProductId);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    // REMOVE PRODUCT FROM PROMOTION

    public async Task RemoveProductAsync(
        int promotionId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        if (productId <= 0)
        {
            throw new BadRequestException(
                "Product ID must be greater than zero.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var promotions = await _context.Promotions
            .FromSqlInterpolated(
                $"""
                SELECT * FROM "Promotions"
                WHERE "Id" = {promotionId}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        var promotion = promotions.SingleOrDefault()
            ?? throw new NotFoundException(
                "Promotion", promotionId);

        var promotionProduct =
            await _context.PromotionProducts
                .SingleOrDefaultAsync(
                    pp => pp.PromotionId == promotionId &&
                          pp.ProductId == productId,
                    cancellationToken)
            ?? throw new NotFoundException(
                "Product is not assigned to this promotion.");

        _context.PromotionProducts.Remove(promotionProduct);

        promotion.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    // PRIVATE HELPERS

    private IQueryable<PromotionDto> ProjectPromotions(
        IQueryable<Promotion> query,
        DateTime now)
    {
        return query.Select(p => new PromotionDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            DiscountPercentage = p.DiscountPercentage,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            BannerUrl = p.BannerUrl,
            IsActive = p.IsActive,

            IsCurrentlyActive =
                p.IsActive &&
                p.StartDate <= now &&
                p.EndDate > now,

            TotalProducts =
                _context.PromotionProducts.Count(pp =>
                    pp.PromotionId == p.Id),

            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        });
    }

    private static bool IsCategoryChainActive(
        int categoryId,
        IReadOnlyDictionary<int, Category> categories)
    {
        var visited = new HashSet<int>();

        int? currentId = categoryId;

        while (currentId.HasValue)
        {
            if (!visited.Add(currentId.Value))
            {
                return false;
            }

            if (!categories.TryGetValue(
                    currentId.Value, out var category))
            {
                return false;
            }

            if (!category.IsActive)
            {
                return false;
            }

            currentId = category.ParentId;
        }

        return true;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
