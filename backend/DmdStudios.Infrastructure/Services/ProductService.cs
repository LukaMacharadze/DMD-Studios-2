using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Products;
using DmdStudios.Application.DTOs.ProductImages;
using DmdStudios.Application.DTOs.ProductSpecifications;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DmdStudios.Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    private readonly IProductDiscountService _discountService;
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<ProductService> _logger;

    private readonly IValidator<CreateProductRequest> _createValidator;

    private readonly IValidator<UpdateProductRequest> _updateValidator;

    private readonly IValidator<ProductQueryParams> _queryValidator;

    public ProductService(
        ApplicationDbContext context,
        IValidator<CreateProductRequest> createValidator,
        IValidator<UpdateProductRequest> updateValidator,
        IValidator<ProductQueryParams> queryValidator,
        IProductDiscountService discountService,
        IFileStorageService fileStorageService,
        ILogger<ProductService> logger)
    {
        _context = context;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _queryValidator = queryValidator;
        _discountService = discountService;
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    private IQueryable<ProductDto> GetProductQuery()
    {
        return
            from product in _context.Products.AsNoTracking()

            join category in _context.Categories
                on product.CategoryId equals category.Id

            join brand in _context.Brands
                on product.BrandId equals (int?)brand.Id
                into brands
            from brand in brands.DefaultIfEmpty()

            join material in _context.Materials
                on product.MaterialId equals (int?)material.Id
                into materials
            from material in materials.DefaultIfEmpty()

            join color in _context.Colors
                on product.ColorId equals (int?)color.Id
                into colors
            from color in colors.DefaultIfEmpty()

            select new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Slug = product.Slug,
                SKU = product.SKU,
                Description = product.Description,
                Price = product.Price,

                CategoryId = product.CategoryId,
                CategoryName = category.Name,

                BrandId = product.BrandId,
                BrandName = brand != null ? brand.Name : null,

                MaterialId = product.MaterialId,
                MaterialName = material != null ? material.Name : null,

                ColorId = product.ColorId,
                ColorName = color != null ? color.Name : null,
                HexCode = color != null ? color.HexCode : null,

                IsActive = product.IsActive,
                IsFeatured = product.IsFeatured,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,

                PrimaryImageUrl = _context.ProductImages
                    .Where(x => x.ProductId == product.Id)
                    .OrderByDescending(x => x.IsPrimary)
                    .ThenBy(x => x.SortOrder)
                    .ThenBy(x => x.Id)
                    .Select(x => x.ImageUrl)
                    .FirstOrDefault()
            };
    }

    public async Task<PagedResult<ProductDto>> GetAllAsync(
        ProductQueryParams queryParams,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        await _queryValidator.ValidateAndThrowAsync(
            queryParams, cancellationToken);

        var query = GetProductQuery();

        if (!includeInactive)
        {
            var activeCategoryIds = await GetActiveCategoryIdsAsync(
                cancellationToken);

            query = query.Where(x =>
                x.IsActive &&
                activeCategoryIds.Contains(x.CategoryId));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var search = queryParams.Search.Trim();

            query = query.Where(x =>
                EF.Functions.ILike(x.Name, $"%{search}%") ||
                EF.Functions.ILike(x.Description, $"%{search}%") ||
                EF.Functions.ILike(x.SKU, $"%{search}%"));
        }

        // Category hierarchy filtering
        if (queryParams.CategoryId.HasValue)
        {
            var categoryIds = await GetCategoryHierarchyIdsAsync(
                queryParams.CategoryId.Value,
                cancellationToken);

            query = query.Where(x =>
                categoryIds.Contains(x.CategoryId));
        }

        if (queryParams.BrandId.HasValue)
        {
            query = query.Where(x =>
                x.BrandId == queryParams.BrandId.Value);
        }

        if (queryParams.MaterialId.HasValue)
        {
            query = query.Where(x =>
                x.MaterialId == queryParams.MaterialId.Value);
        }

        if (queryParams.ColorId.HasValue)
        {
            query = query.Where(x =>
                x.ColorId == queryParams.ColorId.Value);
        }

        if (queryParams.MinPrice.HasValue)
        {
            query = query.Where(x =>
                x.Price >= queryParams.MinPrice.Value);
        }

        if (queryParams.MaxPrice.HasValue)
        {
            query = query.Where(x =>
                x.Price <= queryParams.MaxPrice.Value);
        }

        if (queryParams.IsFeatured.HasValue)
        {
            query = query.Where(x =>
                x.IsFeatured == queryParams.IsFeatured.Value);
        }

        query = queryParams.SortBy switch
        {
            "oldest" => query.OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id),

            "price_asc" => query.OrderBy(x => x.Price)
                .ThenBy(x => x.Id),

            "price_desc" => query.OrderByDescending(x => x.Price)
                .ThenBy(x => x.Id),

            "name_asc" => query.OrderBy(x => x.Name)
                .ThenBy(x => x.Id),

            "name_desc" => query.OrderByDescending(x => x.Name)
                .ThenBy(x => x.Id),

            _ => query.OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var offset =
            ((long)queryParams.PageNumber - 1) * queryParams.PageSize;

        var items = offset >= totalCount
            ? new List<ProductDto>()
            : await query
                .Skip((int)offset)
                .Take(queryParams.PageSize)
                .ToListAsync(cancellationToken);

        await ApplyDiscountsAsync(items, cancellationToken);

        return new PagedResult<ProductDto>
        {
            Items = items,
            PageNumber = queryParams.PageNumber,
            PageSize = queryParams.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ProductDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = GetProductQuery();

        if (!includeInactive)
        {
            var activeCategoryIds = await GetActiveCategoryIdsAsync(
                cancellationToken);

            query = query.Where(x =>
                x.IsActive &&
                activeCategoryIds.Contains(x.CategoryId));
        }

        var product = await query.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

        if (product == null)
        {
            throw new NotFoundException("Product", id);
        }

        await ApplyDiscountsAsync(
            new[] { product },
            cancellationToken);

        await LoadProductDetailsAsync(
            product,
            cancellationToken);

        return product;
    }

    public async Task<ProductDto> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var activeCategoryIds = await GetActiveCategoryIdsAsync(
            cancellationToken);

        var product = await GetProductQuery()
            .Where(x =>
                x.IsActive &&
                activeCategoryIds.Contains(x.CategoryId))
            .FirstOrDefaultAsync(
                x => x.Slug == slug,
                cancellationToken);

        if (product == null)
        {
            throw new NotFoundException("Product", slug);
        }

        await ApplyDiscountsAsync(
            new[] { product },
            cancellationToken);

        await LoadProductDetailsAsync(
            product,
            cancellationToken);

        return product;
    }

    public async Task<ProductDto> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        var sku = request.SKU.Trim();

        await EnsureUniqueProductAsync(
            request.Slug,
            sku,
            null,
            cancellationToken);

        await ValidateReferencesAsync(
            request.CategoryId,
            request.BrandId,
            request.MaterialId,
            request.ColorId,
            cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var product = new Product
        {
            Name = request.Name.Trim(),
            Slug = request.Slug,
            SKU = sku,
            Description = request.Description.Trim(),
            Price = request.Price,
            CategoryId = request.CategoryId,
            BrandId = request.BrandId,
            MaterialId = request.MaterialId,
            ColorId = request.ColorId,
            IsActive = request.IsActive,
            IsFeatured = request.IsFeatured,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);

        await _context.SaveChangesAsync(cancellationToken);

        var inventory = new Inventory
        {
            ProductId = product.Id,
            Quantity = 0,
            MinimumStock = 0,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Inventories.Add(inventory);

        await _context.SaveChangesAsync(cancellationToken);

        var result = await GetByIdAsync(
            product.Id,
            true,
            cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<ProductDto> UpdateAsync(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        var product = await _context.Products
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (product == null)
        {
            throw new NotFoundException("Product", id);
        }

        var sku = request.SKU.Trim();

        await EnsureUniqueProductAsync(
            request.Slug,
            sku,
            id,
            cancellationToken);

        await ValidateReferencesAsync(
            request.CategoryId,
            request.BrandId,
            request.MaterialId,
            request.ColorId,
            cancellationToken);

        product.Name = request.Name.Trim();
        product.Slug = request.Slug;
        product.SKU = sku;
        product.Description = request.Description.Trim();
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;
        product.BrandId = request.BrandId;
        product.MaterialId = request.MaterialId;
        product.ColorId = request.ColorId;
        product.IsActive = request.IsActive;
        product.IsFeatured = request.IsFeatured;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(
            product.Id,
            true,
            cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var products = await _context.Products
            .FromSqlInterpolated(
                $"SELECT * FROM \"Products\" WHERE \"Id\" = {id} FOR UPDATE")
            .AsTracking()
            .ToListAsync(cancellationToken);

        var product = products.SingleOrDefault();

        if (product == null)
        {
            throw new NotFoundException("Product", id);
        }

        var hasOrders = await _context.OrderItems
            .AnyAsync(
                x => x.ProductId == id,
                cancellationToken);

        if (hasOrders)
        {
            throw new ConflictException(
                "Cannot delete a product associated with orders.");
        }

        var hasCartItems = await _context.CartItems
            .AnyAsync(
                x => x.ProductId == id,
                cancellationToken);

        if (hasCartItems)
        {
            throw new ConflictException(
                "Cannot delete a product associated with shopping carts.");
        }

        var hasReviews = await _context.Reviews
            .AnyAsync(
                x => x.ProductId == id,
                cancellationToken);

        if (hasReviews)
        {
            throw new ConflictException(
                "Cannot delete a product associated with reviews.");
        }

        var inventory = await _context.Inventories
            .FirstOrDefaultAsync(
                x => x.ProductId == id,
                cancellationToken);

        if (inventory != null)
        {
            var hasMovements = await _context.InventoryMovements
                .AnyAsync(
                    x => x.InventoryId == inventory.Id,
                    cancellationToken);

            if (hasMovements)
            {
                throw new ConflictException(
                    "Cannot delete a product with inventory movement history.");
            }

            if (inventory.Quantity > 0)
            {
                throw new ConflictException(
                    "Cannot delete a product with remaining stock.");
            }

            _context.Inventories.Remove(inventory);
        }

        var imageUrls = await _context.ProductImages
            .AsNoTracking()
            .Where(x => x.ProductId == id)
            .Select(x => x.ImageUrl)
            .ToListAsync(cancellationToken);

        _context.Products.Remove(product);

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        foreach (var imageUrl in imageUrls.Distinct())
        {
            try
            {
                await _fileStorageService.DeleteImageAsync(
                    imageUrl, CancellationToken.None);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Failed to delete image file {ImageUrl} for product {ProductId}.",
                    imageUrl,
                    id);
            }
        }
    }

    private async Task LoadProductDetailsAsync(
        ProductDto product,
        CancellationToken cancellationToken)
    {
        product.Images = await _context.ProductImages
            .AsNoTracking()
            .Where(x => x.ProductId == product.Id)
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

        product.PrimaryImageUrl =
            product.Images.FirstOrDefault()?.ImageUrl;

        product.Specifications = await _context.ProductSpecifications
            .AsNoTracking()
            .Where(x => x.ProductId == product.Id)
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

    private async Task ApplyDiscountsAsync(
        IReadOnlyCollection<ProductDto> products,
        CancellationToken cancellationToken)
    {
        if (products.Count == 0)
        {
            return;
        }

        var discounts = await _discountService.GetDiscountsAsync(
            products.Select(p => p.Id),
            cancellationToken);

        foreach (var product in products)
        {
            var discount = discounts[product.Id];

            product.Price = discount.OriginalPrice;
            product.PromotionId = discount.PromotionId;
            product.PromotionName = discount.PromotionName;
            product.DiscountPercentage = discount.DiscountPercentage;
            product.DiscountAmount = discount.DiscountAmount;
            product.FinalPrice = discount.FinalPrice;
        }
    }

    private async Task EnsureUniqueProductAsync(
        string slug,
        string sku,
        int? excludeId,
        CancellationToken cancellationToken)
    {
        var query = _context.Products.AsNoTracking();

        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }

        var slugExists = await query.AnyAsync(
            x => x.Slug == slug,
            cancellationToken);

        if (slugExists)
        {
            throw new ConflictException(
                "A product with this slug already exists.");
        }

        var skuExists = await query.AnyAsync(
            x => x.SKU == sku,
            cancellationToken);

        if (skuExists)
        {
            throw new ConflictException(
                "A product with this SKU already exists.");
        }
    }

    private async Task ValidateReferencesAsync(
        int categoryId,
        int? brandId,
        int? materialId,
        int? colorId,
        CancellationToken cancellationToken)
    {
        var activeCategoryIds = await GetActiveCategoryIdsAsync(
            cancellationToken);

        if (!activeCategoryIds.Contains(categoryId))
        {
            throw new BadRequestException(
                "Category does not exist or is inactive.");
        }

        if (brandId.HasValue)
        {
            var brandExists = await _context.Brands.AnyAsync(
                x => x.Id == brandId.Value && x.IsActive,
                cancellationToken);

            if (!brandExists)
            {
                throw new BadRequestException(
                    "Brand does not exist or is inactive.");
            }
        }

        if (materialId.HasValue)
        {
            var materialExists = await _context.Materials.AnyAsync(
                x => x.Id == materialId.Value && x.IsActive,
                cancellationToken);

            if (!materialExists)
            {
                throw new BadRequestException(
                    "Material does not exist or is inactive.");
            }
        }

        if (colorId.HasValue)
        {
            var colorExists = await _context.Colors.AnyAsync(
                x => x.Id == colorId.Value && x.IsActive,
                cancellationToken);

            if (!colorExists)
            {
                throw new BadRequestException(
                    "Color does not exist or is inactive.");
            }
        }
    }

    // Returns the selected category and all its descendants.
    private async Task<List<int>> GetCategoryHierarchyIdsAsync(
        int categoryId,
        CancellationToken cancellationToken)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Select(x => new
            {
                x.Id,
                x.ParentId
            })
            .ToListAsync(cancellationToken);

        if (!categories.Any(x => x.Id == categoryId))
        {
            return new List<int>();
        }

        var childrenByParent = categories
            .Where(x => x.ParentId.HasValue)
            .ToLookup(
                x => x.ParentId!.Value,
                x => x.Id);

        var categoryIds = new HashSet<int>();

        var pendingCategories = new Queue<int>();

        pendingCategories.Enqueue(categoryId);

        while (pendingCategories.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var currentId = pendingCategories.Dequeue();

            if (!categoryIds.Add(currentId))
            {
                continue;
            }

            foreach (var childId in childrenByParent[currentId])
            {
                pendingCategories.Enqueue(childId);
            }
        }

        return categoryIds.ToList();
    }

    private async Task<List<int>> GetActiveCategoryIdsAsync(
        CancellationToken cancellationToken)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Select(x => new
            {
                x.Id,
                x.ParentId,
                x.IsActive
            })
            .ToListAsync(cancellationToken);

        var categoryMap = categories.ToDictionary(x => x.Id);

        var activeCategoryIds = new List<int>();

        foreach (var category in categories)
        {
            var visited = new HashSet<int>();

            int? currentId = category.Id;

            var isActive = true;

            while (currentId.HasValue)
            {
                if (!visited.Add(currentId.Value) ||
                    !categoryMap.TryGetValue(
                        currentId.Value,
                        out var currentCategory) ||
                    !currentCategory.IsActive)
                {
                    isActive = false;
                    break;
                }

                currentId = currentCategory.ParentId;
            }

            if (isActive)
            {
                activeCategoryIds.Add(category.Id);
            }
        }

        return activeCategoryIds;
    }
}