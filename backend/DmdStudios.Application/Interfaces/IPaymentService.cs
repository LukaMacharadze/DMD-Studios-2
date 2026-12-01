using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Payments;

namespace DmdStudios.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentDto> CreateAsync(
        Guid userId,
        CreatePaymentRequest request,
        CancellationToken cancellationToken = default);

    Task<PaymentDto> GetMyPaymentByOrderIdAsync(
        Guid userId,
        int orderId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<PaymentDto>> GetMyPaymentsAsync(
        Guid userId,
        PaymentQueryParams query,
        CancellationToken cancellationToken = default);

    Task<PagedResult<PaymentDto>> GetAllAsync(
        PaymentQueryParams query,
        CancellationToken cancellationToken = default);

    Task<PaymentDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<PaymentDto> GetByOrderIdAsync(
        int orderId,
        CancellationToken cancellationToken = default);

    Task<PaymentDto> UpdateStatusAsync(
        int id,
        Guid changedByUserId,
        UpdatePaymentStatusRequest request,
        CancellationToken cancellationToken = default);
}