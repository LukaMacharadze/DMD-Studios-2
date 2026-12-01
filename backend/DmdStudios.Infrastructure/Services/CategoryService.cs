using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Categories;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IValidator<CreateCategoryRequest> _createValidator;
    private readonly IValidator<UpdateCategoryRequest> _updateValidator;

    public CategoryService(
        ApplicationDbContext dbContext,
        IValidator<CreateCategoryRequest> createValidator,
        IValidator<UpdateCategoryRequest> updateValidator)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var categories = await GetCategoriesAsync(
            includeInactive, cancellationToken);

        return categories
            .OrderBy(x => x.Name)
            .ToList();
    }

    public async Task<IReadOnlyList<CategoryTreeDto>> GetTreeAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var categories = await GetCategoriesAsync(
            includeInactive, cancellationToken);

        var nodes = categories.ToDictionary(
            x => x.Id,
            x => new CategoryTreeDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                ImageUrl = x.ImageUrl,
                ParentId = x.ParentId,
                IsActive = x.IsActive
            });

        var roots = new List<CategoryTreeDto>();

        foreach (var node in nodes.Values.OrderBy(x => x.Name))
        {
            if (node.ParentId.HasValue &&
                nodes.TryGetValue(node.ParentId.Value, out var parent))
            {
                parent.Children.Add(node);
            }
            else if (!node.ParentId.HasValue)
            {
                roots.Add(node);
            }
        }

        return roots;
    }

    public async Task<CategoryDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var categories = await GetCategoriesAsync(
            includeInactive, cancellationToken);

        return categories.FirstOrDefault(x => x.Id == id)
            ?? throw new NotFoundException("Category", id);
    }

    public async Task<CategoryDto> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var categories = await GetCategoriesAsync(
            false, cancellationToken);

        return categories.FirstOrDefault(x => x.Slug == slug)
            ?? throw new NotFoundException("Category", slug);
    }

    public async Task<CategoryDto> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await EnsureUniqueSlugAsync(
            request.Slug, null, cancellationToken);

        await ValidateParentAsync(
            request.ParentId, null, cancellationToken);

        var category = new Category
        {
            Name = request.Name.Trim(),
            Slug = request.Slug,
            Description = request.Description?.Trim(),
            ImageUrl = request.ImageUrl?.Trim(),
            ParentId = request.ParentId,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Categories.Add(category);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(
            category.Id, true, cancellationToken);
    }

    public async Task<CategoryDto> UpdateAsync(
        int id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        var category = await _dbContext.Categories
            .FirstOrDefaultAsync(
                x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException("Category", id);

        await EnsureUniqueSlugAsync(
            request.Slug, id, cancellationToken);

        await ValidateParentAsync(
            request.ParentId, id, cancellationToken);

        category.Name = request.Name.Trim();
        category.Slug = request.Slug;
        category.Description = request.Description?.Trim();
        category.ImageUrl = request.ImageUrl?.Trim();
        category.ParentId = request.ParentId;
        category.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(
            id, true, cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var category = await _dbContext.Categories
            .FirstOrDefaultAsync(
                x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException("Category", id);

        var hasChildren = await _dbContext.Categories
            .AnyAsync(x => x.ParentId == id, cancellationToken);

        if (hasChildren)
        {
            throw new ConflictException(
                "Cannot delete a category that has child categories.");
        }

        var hasProducts = await _dbContext.Products
            .AnyAsync(x => x.CategoryId == id, cancellationToken);

        if (hasProducts)
        {
            throw new ConflictException(
                "Cannot delete a category that contains products.");
        }

        _dbContext.Categories.Remove(category);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<List<CategoryDto>> GetCategoriesAsync(
        bool includeInactive,
        CancellationToken cancellationToken)
    {
        var categories = await _dbContext.Categories
            .AsNoTracking()
            .Select(x => new CategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Slug = x.Slug,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                ParentId = x.ParentId,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var lookup = categories.ToDictionary(x => x.Id);

        foreach (var category in categories)
        {
            if (category.ParentId.HasValue &&
                lookup.TryGetValue(
                    category.ParentId.Value, out var parent))
            {
                category.ParentName = parent.Name;
            }
        }

        if (includeInactive)
        {
            return categories;
        }

        return categories
            .Where(x => IsVisible(x, lookup))
            .ToList();
    }

    private static bool IsVisible(
        CategoryDto category,
        Dictionary<int, CategoryDto> lookup)
    {
        var visited = new HashSet<int>();
        var current = category;

        while (true)
        {
            if (!current.IsActive || !visited.Add(current.Id))
            {
                return false;
            }

            if (!current.ParentId.HasValue)
            {
                return true;
            }

            if (!lookup.TryGetValue(
                current.ParentId.Value, out var parent))
            {
                return false;
            }

            current = parent;
        }
    }

    private async Task EnsureUniqueSlugAsync(
        string slug,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Categories
            .AnyAsync(
                x => x.Slug == slug &&
                     (!excludedId.HasValue || x.Id != excludedId.Value),
                cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                "A category with this slug already exists.");
        }
    }

    private async Task ValidateParentAsync(
        int? parentId,
        int? categoryId,
        CancellationToken cancellationToken)
    {
        var visited = new HashSet<int>();

        while (parentId.HasValue)
        {
            if (categoryId == parentId ||
                !visited.Add(parentId.Value))
            {
                throw new BadRequestException(
                    "Circular category relationships are not allowed.");
            }

            var parent = await _dbContext.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == parentId.Value,
                    cancellationToken);

            if (parent is null)
            {
                throw new NotFoundException(
                    "Category", parentId.Value);
            }

            parentId = parent.ParentId;
        }
    }
}