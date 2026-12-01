using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Orders;

namespace DmdStudios.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(
        Guid userId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<OrderDto>> GetMyOrdersAsync(
        Guid userId,
        OrderQueryParams query,
        CancellationToken cancellationToken = default);

    Task<OrderDto> GetMyOrderByIdAsync(
        Guid userId,
        int orderId,
        CancellationToken cancellationToken = default);

    Task<PagedResult<OrderDto>> GetAllAsync(
        OrderQueryParams query,
        CancellationToken cancellationToken = default);

    Task<OrderDto> GetByIdAsync(
        int orderId,
        CancellationToken cancellationToken = default);

    Task<OrderDto> UpdateStatusAsync(
        int orderId,
        Guid changedByUserId,
        UpdateOrderStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderDto> CancelMyOrderAsync(
        Guid userId,
        int orderId,
        CancellationToken cancellationToken = default);
}