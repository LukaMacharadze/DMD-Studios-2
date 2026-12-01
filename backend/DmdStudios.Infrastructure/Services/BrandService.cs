using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Brands;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class BrandService : IBrandService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IValidator<CreateBrandRequest> _createValidator;
    private readonly IValidator<UpdateBrandRequest> _updateValidator;

    public BrandService(
        ApplicationDbContext dbContext,
        IValidator<CreateBrandRequest> createValidator,
        IValidator<UpdateBrandRequest> updateValidator)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<BrandDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Brands.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var brands = await query
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return brands.Select(MapToDto).ToList();
    }

    public async Task<BrandDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Brands.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var brand = await query.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

        if (brand is null)
        {
            throw new NotFoundException("Brand", id);
        }

        return MapToDto(brand);
    }

    public async Task<BrandDto> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        var brand = await _dbContext.Brands
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Slug == slug && x.IsActive,
                cancellationToken);

        if (brand is null)
        {
            throw new NotFoundException("Brand", slug);
        }

        return MapToDto(brand);
    }

    public async Task<BrandDto> CreateAsync(
        CreateBrandRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        await EnsureUniqueSlugAsync(
            request.Slug,
            null,
            cancellationToken);

        var brand = new Brand
        {
            Name = request.Name.Trim(),
            Slug = request.Slug,
            Description = request.Description?.Trim(),
            LogoUrl = request.LogoUrl?.Trim(),
            IsActive = request.IsActive
        };

        _dbContext.Brands.Add(brand);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(brand);
    }

    public async Task<BrandDto> UpdateAsync(
        int id,
        UpdateBrandRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var brand = await _dbContext.Brands
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (brand is null)
        {
            throw new NotFoundException("Brand", id);
        }

        await EnsureUniqueSlugAsync(
            request.Slug,
            id,
            cancellationToken);

        brand.Name = request.Name.Trim();
        brand.Slug = request.Slug;
        brand.Description = request.Description?.Trim();
        brand.LogoUrl = request.LogoUrl?.Trim();
        brand.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(brand);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var brand = await _dbContext.Brands
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (brand is null)
        {
            throw new NotFoundException("Brand", id);
        }

        var hasProducts = await _dbContext.Products
            .AnyAsync(
                x => x.BrandId == id,
                cancellationToken);

        if (hasProducts)
        {
            throw new ConflictException(
                "Cannot delete a brand that contains products.");
        }

        _dbContext.Brands.Remove(brand);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureUniqueSlugAsync(
        string slug,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Brands.AnyAsync(
            x => x.Slug == slug &&
                 (excludedId == null || x.Id != excludedId),
            cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                "A brand with this slug already exists.");
        }
    }

    private static BrandDto MapToDto(Brand brand)
    {
        return new BrandDto
        {
            Id = brand.Id,
            Name = brand.Name,
            Slug = brand.Slug,
            Description = brand.Description,
            LogoUrl = brand.LogoUrl,
            IsActive = brand.IsActive
        };
    }
}