using DmdStudios.Application.DTOs.DeliveryMethods;

namespace DmdStudios.Application.Interfaces;

public interface IDeliveryMethodService
{
    Task<IReadOnlyList<DeliveryMethodDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<DeliveryMethodDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<DeliveryMethodDto> CreateAsync(
        CreateDeliveryMethodRequest request,
        CancellationToken cancellationToken = default);

    Task<DeliveryMethodDto> UpdateAsync(
        int id,
        UpdateDeliveryMethodRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}