using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Addresses;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class AddressService : IAddressService
{
    private readonly ApplicationDbContext _context;
    private readonly IValidator<CreateAddressRequest> _createValidator;
    private readonly IValidator<UpdateAddressRequest> _updateValidator;

    public AddressService(
        ApplicationDbContext context,
        IValidator<CreateAddressRequest> createValidator,
        IValidator<UpdateAddressRequest> updateValidator)
    {
        _context = context;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<AddressDto>> GetAllAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var addresses = await _context.Addresses
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.IsDefault)
            .ThenByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync(cancellationToken);

        return addresses.Select(MapToDto).ToList();
    }

    public async Task<AddressDto> GetByIdAsync(
        Guid userId,
        int addressId,
        CancellationToken cancellationToken = default)
    {
        var address = await _context.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == addressId &&
                     x.UserId == userId,
                cancellationToken);

        if (address is null)
        {
            throw new NotFoundException("Address", addressId);
        }

        return MapToDto(address);
    }

    public async Task<AddressDto> GetDefaultAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var address = await _context.Addresses
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.UserId == userId && x.IsDefault,
                cancellationToken);

        if (address is null)
        {
            throw new NotFoundException(
                "Default address was not found.");
        }

        return MapToDto(address);
    }

    public async Task<AddressDto> CreateAsync(
        Guid userId,
        CreateAddressRequest request,
        CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockUserAsync(userId, cancellationToken);

        var hasAddresses = await _context.Addresses
            .AnyAsync(
                x => x.UserId == userId,
                cancellationToken);

        var hasDefault = await _context.Addresses
            .AnyAsync(
                x => x.UserId == userId && x.IsDefault,
                cancellationToken);

        var isDefault =
            !hasAddresses || !hasDefault || request.IsDefault;

        if (isDefault)
        {
            await ClearDefaultAsync(
                userId,
                cancellationToken);
        }

        var address = new Address
        {
            UserId = userId,
            RecipientName = request.RecipientName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Country = request.Country.Trim(),
            City = request.City.Trim(),
            Street = request.Street.Trim(),
            BuildingNumber = request.BuildingNumber.Trim(),
            Apartment = NormalizeOptional(request.Apartment),
            PostalCode = NormalizeOptional(request.PostalCode),
            AdditionalInfo = NormalizeOptional(
                request.AdditionalInfo),
            IsDefault = isDefault,
            CreatedAt = DateTime.UtcNow
        };

        _context.Addresses.Add(address);

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return MapToDto(address);
    }

    public async Task<AddressDto> UpdateAsync(
        Guid userId,
        int addressId,
        UpdateAddressRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request,
            cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockUserAsync(userId, cancellationToken);

        var address = await GetOwnedAddressAsync(
            userId,
            addressId,
            cancellationToken);

        if (request.IsDefault && !address.IsDefault)
        {
            await ClearDefaultAsync(
                userId,
                cancellationToken);

            address.IsDefault = true;
        }

        address.RecipientName = request.RecipientName.Trim();
        address.PhoneNumber = request.PhoneNumber.Trim();
        address.Country = request.Country.Trim();
        address.City = request.City.Trim();
        address.Street = request.Street.Trim();
        address.BuildingNumber = request.BuildingNumber.Trim();

        address.Apartment =
            NormalizeOptional(request.Apartment);

        address.PostalCode =
            NormalizeOptional(request.PostalCode);

        address.AdditionalInfo =
            NormalizeOptional(request.AdditionalInfo);

        address.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return MapToDto(address);
    }

    public async Task<AddressDto> SetDefaultAsync(
        Guid userId,
        int addressId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockUserAsync(userId, cancellationToken);

        var address = await GetOwnedAddressAsync(
            userId,
            addressId,
            cancellationToken);

        if (!address.IsDefault)
        {
            await ClearDefaultAsync(
                userId,
                cancellationToken);

            address.IsDefault = true;
            address.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return MapToDto(address);
    }

    public async Task DeleteAsync(
        Guid userId,
        int addressId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await LockUserAsync(userId, cancellationToken);

        var address = await GetOwnedAddressAsync(
            userId,
            addressId,
            cancellationToken);

        var wasDefault = address.IsDefault;

        _context.Addresses.Remove(address);

        await _context.SaveChangesAsync(cancellationToken);

        if (wasDefault)
        {
            var replacement = await _context.Addresses
                .Where(x => x.UserId == userId)
                .OrderBy(x => x.CreatedAt)
                .ThenBy(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (replacement is not null)
            {
                replacement.IsDefault = true;
                replacement.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync(
                    cancellationToken);
            }
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<Address> GetOwnedAddressAsync(
        Guid userId,
        int addressId,
        CancellationToken cancellationToken)
    {
        var address = await _context.Addresses
            .FirstOrDefaultAsync(
                x => x.Id == addressId &&
                     x.UserId == userId,
                cancellationToken);

        if (address is null)
        {
            throw new NotFoundException("Address", addressId);
        }

        return address;
    }

    private async Task ClearDefaultAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var defaultAddresses = await _context.Addresses
            .Where(x => x.UserId == userId && x.IsDefault)
            .ToListAsync(cancellationToken);

        foreach (var address in defaultAddresses)
        {
            address.IsDefault = false;
            address.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task LockUserAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var users = await _context.Users
            .FromSqlInterpolated(
                $"""
                SELECT *
                FROM "AspNetUsers"
                WHERE "Id" = {userId}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        var user = users.SingleOrDefault();

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException(
                "User account is unavailable.");
        }
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static AddressDto MapToDto(Address address)
    {
        return new AddressDto
        {
            Id = address.Id,
            UserId = address.UserId,
            RecipientName = address.RecipientName,
            PhoneNumber = address.PhoneNumber,
            Country = address.Country,
            City = address.City,
            Street = address.Street,
            BuildingNumber = address.BuildingNumber,
            Apartment = address.Apartment,
            PostalCode = address.PostalCode,
            AdditionalInfo = address.AdditionalInfo,
            IsDefault = address.IsDefault,
            CreatedAt = address.CreatedAt,
            UpdatedAt = address.UpdatedAt
        };
    }
}