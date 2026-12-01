
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Colors;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class ColorService : IColorService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IValidator<CreateColorRequest> _createValidator;
    private readonly IValidator<UpdateColorRequest> _updateValidator;

    public ColorService(
        ApplicationDbContext dbContext,
        IValidator<CreateColorRequest> createValidator,
        IValidator<UpdateColorRequest> updateValidator)
    {
        _dbContext = dbContext;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<ColorDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Colors.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var colors = await query
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return colors.Select(MapToDto).ToList();
    }

    public async Task<ColorDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Colors.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var color = await query.FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken);

        if (color is null)
        {
            throw new NotFoundException("Color", id);
        }

        return MapToDto(color);
    }

    public async Task<ColorDto> CreateAsync(
        CreateColorRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var name = request.Name.Trim();
        var hexCode = request.HexCode.Trim().ToUpperInvariant();

        await EnsureUniqueNameAsync(
            name,
            null,
            cancellationToken);

        await EnsureUniqueHexCodeAsync(
            hexCode,
            null,
            cancellationToken);

        var color = new Color
        {
            Name = name,
            HexCode = hexCode,
            IsActive = request.IsActive
        };

        _dbContext.Colors.Add(color);

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(color);
    }

    public async Task<ColorDto> UpdateAsync(
        int id,
        UpdateColorRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var color = await _dbContext.Colors
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (color is null)
        {
            throw new NotFoundException("Color", id);
        }

        var name = request.Name.Trim();
        var hexCode = request.HexCode.Trim().ToUpperInvariant();

        await EnsureUniqueNameAsync(
            name,
            id,
            cancellationToken);

        await EnsureUniqueHexCodeAsync(
            hexCode,
            id,
            cancellationToken);

        color.Name = name;
        color.HexCode = hexCode;
        color.IsActive = request.IsActive;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(color);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var color = await _dbContext.Colors
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (color is null)
        {
            throw new NotFoundException("Color", id);
        }

        var hasProducts = await _dbContext.Products
            .AnyAsync(
                x => x.ColorId == id,
                cancellationToken);

        if (hasProducts)
        {
            throw new ConflictException(
                "Cannot delete a color that contains products.");
        }

        _dbContext.Colors.Remove(color);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureUniqueNameAsync(
        string name,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Colors
            .AnyAsync(
                x => x.Name == name &&
                     (excludedId == null || x.Id != excludedId),
                cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                "A color with this name already exists.");
        }
    }

    private async Task EnsureUniqueHexCodeAsync(
        string hexCode,
        int? excludedId,
        CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Colors
            .AnyAsync(
                x => x.HexCode == hexCode &&
                     (excludedId == null || x.Id != excludedId),
                cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                "A color with this hex code already exists.");
        }
    }

    private static ColorDto MapToDto(Color color)
    {
        return new ColorDto
        {
            Id = color.Id,
            Name = color.Name,
            HexCode = color.HexCode,
            IsActive = color.IsActive
        };
    }
}
