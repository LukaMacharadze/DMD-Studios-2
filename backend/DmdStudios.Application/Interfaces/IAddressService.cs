using DmdStudios.Application.DTOs.Addresses;

namespace DmdStudios.Application.Interfaces;

public interface IAddressService
{
    Task<IReadOnlyList<AddressDto>> GetAllAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<AddressDto> GetByIdAsync(
        Guid userId,
        int addressId,
        CancellationToken cancellationToken = default);

    Task<AddressDto> GetDefaultAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<AddressDto> CreateAsync(
        Guid userId,
        CreateAddressRequest request,
        CancellationToken cancellationToken = default);

    Task<AddressDto> UpdateAsync(
        Guid userId,
        int addressId,
        UpdateAddressRequest request,
        CancellationToken cancellationToken = default);

    Task<AddressDto> SetDefaultAsync(
        Guid userId,
        int addressId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid userId,
        int addressId,
        CancellationToken cancellationToken = default);
}