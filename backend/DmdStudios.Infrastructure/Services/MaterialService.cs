using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Materials;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class MaterialService : IMaterialService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IValidator<CreateMaterialRequest> _createValidator;
    private readonly IValidator<UpdateMaterialRequest> _updateValidator;

    public MaterialService(
        ApplicationDbContext dbContext,
        IValidator<CreateMaterialRequest> createValidator,
        IValidator<UpdateMaterialRequest> updateValidator)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<MaterialDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Materials.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var materials = await query
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return materials.Select(MapToDto).ToList();
    }

    public async Task<MaterialDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Materials.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var material = await query.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

        if (material is null)
        {
            throw new NotFoundException("Material", id);
        }

        return MapToDto(material);
    }

    public async Task<MaterialDto> CreateAsync(
        CreateMaterialRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var name = request.Name.Trim();

        await EnsureUniqueNameAsync(
            name,
            null,
            cancellationToken);

        var material = new Material
        {
            Name = name,
            Description = request.Description?.Trim(),
            IsActive = request.IsActive
        };

        _dbContext.Materials.Add(material);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(material);
    }

    public async Task<MaterialDto> UpdateAsync(
        int id,
        UpdateMaterialRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var material = await _dbContext.Materials
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (material is null)
        {
            throw new NotFoundException("Material", id);
        }

        var name = request.Name.Trim();

        await EnsureUniqueNameAsync(
            name,
            id,
            cancellationToken);

        material.Name = name;
        material.Description = request.Description?.Trim();
        material.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(material);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var material = await _dbContext.Materials
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (material is null)
        {
            throw new NotFoundException("Material", id);
        }

        var hasProducts = await _dbContext.Products
            .AnyAsync(
                x => x.MaterialId == id,
                cancellationToken);

        if (hasProducts)
        {
            throw new ConflictException(
                "Cannot delete a material that contains products.");
        }

        _dbContext.Materials.Remove(material);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureUniqueNameAsync(
        string name,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Materials
            .AnyAsync(
                x => x.Name == name &&
                     (excludedId == null || x.Id != excludedId),
                cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                "A material with this name already exists.");
        }
    }

    private static MaterialDto MapToDto(Material material)
    {
        return new MaterialDto
        {
            Id = material.Id,
            Name = material.Name,
            Description = material.Description,
            IsActive = material.IsActive
        };
    }
}