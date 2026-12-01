using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.DeliveryMethods;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class DeliveryMethodService : IDeliveryMethodService
{
    private readonly ApplicationDbContext _context;

    private readonly IValidator<CreateDeliveryMethodRequest>
        _createValidator;

    private readonly IValidator<UpdateDeliveryMethodRequest>
        _updateValidator;

    public DeliveryMethodService(
        ApplicationDbContext context,
        IValidator<CreateDeliveryMethodRequest> createValidator,
        IValidator<UpdateDeliveryMethodRequest> updateValidator)
    {
        _context = context;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<DeliveryMethodDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.DeliveryMethods.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        return await query
            .OrderBy(x => x.Price)
            .ThenBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Select(x => new DeliveryMethodDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                EstimatedMinDays = x.EstimatedMinDays,
                EstimatedMaxDays = x.EstimatedMaxDays,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<DeliveryMethodDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.DeliveryMethods.AsNoTracking();

        if (!includeInactive)
        {
            query = query.Where(x => x.IsActive);
        }

        var deliveryMethod = await query
            .SingleOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (deliveryMethod is null)
        {
            throw new NotFoundException("Delivery method", id);
        }

        return MapToDto(deliveryMethod);
    }

    public async Task<DeliveryMethodDto> CreateAsync(
        CreateDeliveryMethodRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var name = request.Name.Trim();

        var exists = await _context.DeliveryMethods
            .AnyAsync(
                x => x.Name == name,
                cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                $"Delivery method '{name}' already exists.");
        }

        var deliveryMethod = new DeliveryMethod
        {
            Name = name,

            Description = string.IsNullOrWhiteSpace(
                request.Description)
                    ? null
                    : request.Description.Trim(),

            Price = request.Price,
            EstimatedMinDays = request.EstimatedMinDays,
            EstimatedMaxDays = request.EstimatedMaxDays,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _context.DeliveryMethods.Add(deliveryMethod);

        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(deliveryMethod);
    }

    public async Task<DeliveryMethodDto> UpdateAsync(
        int id,
        UpdateDeliveryMethodRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        var deliveryMethod = await _context.DeliveryMethods
            .SingleOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (deliveryMethod is null)
        {
            throw new NotFoundException("Delivery method", id);
        }

        var name = request.Name.Trim();

        var exists = await _context.DeliveryMethods
            .AnyAsync(
                x => x.Name == name && x.Id != id,
                cancellationToken);

        if (exists)
        {
            throw new ConflictException(
                $"Delivery method '{name}' already exists.");
        }

        deliveryMethod.Name = name;

        deliveryMethod.Description =
            string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim();

        deliveryMethod.Price = request.Price;
        deliveryMethod.EstimatedMinDays =
            request.EstimatedMinDays;

        deliveryMethod.EstimatedMaxDays =
            request.EstimatedMaxDays;

        deliveryMethod.IsActive = request.IsActive;
        deliveryMethod.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return MapToDto(deliveryMethod);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var deliveryMethod = await _context.DeliveryMethods
            .SingleOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (deliveryMethod is null)
        {
            throw new NotFoundException("Delivery method", id);
        }

        var hasOrders = await _context.Orders
            .AnyAsync(
                x => x.DeliveryMethodId == id,
                cancellationToken);

        if (hasOrders)
        {
            throw new ConflictException(
                "Cannot delete a delivery method associated " +
                "with existing orders. Deactivate it instead.");
        }

        _context.DeliveryMethods.Remove(deliveryMethod);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static DeliveryMethodDto MapToDto(
        DeliveryMethod deliveryMethod)
    {
        return new DeliveryMethodDto
        {
            Id = deliveryMethod.Id,
            Name = deliveryMethod.Name,
            Description = deliveryMethod.Description,
            Price = deliveryMethod.Price,
            EstimatedMinDays = deliveryMethod.EstimatedMinDays,
            EstimatedMaxDays = deliveryMethod.EstimatedMaxDays,
            IsActive = deliveryMethod.IsActive,
            CreatedAt = deliveryMethod.CreatedAt,
            UpdatedAt = deliveryMethod.UpdatedAt
        };
    }
}