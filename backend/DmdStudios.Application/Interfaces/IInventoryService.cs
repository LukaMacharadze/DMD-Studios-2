using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Inventories;

namespace DmdStudios.Application.Interfaces;

public interface IInventoryService
{
    Task<PagedResult<InventoryDto>> GetAllAsync(
        InventoryQueryParams query,
        CancellationToken cancellationToken = default);

    Task<InventoryDto> GetByProductIdAsync(
        int productId,
        CancellationToken cancellationToken = default);

    Task<InventoryDto> StockInAsync(
        int productId,
        StockInRequest request,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<InventoryDto> StockOutAsync(
        int productId,
        StockOutRequest request,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<InventoryDto> AdjustStockAsync(
        int productId,
        StockAdjustmentRequest request,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<InventoryDto> UpdateMinimumStockAsync(
        int productId,
        UpdateMinimumStockRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<InventoryMovementDto>> GetMovementsAsync(
        InventoryMovementQueryParams query,
        CancellationToken cancellationToken = default);

        Task<ProductAvailabilityDto> GetProductAvailabilityAsync(
    int productId,
    CancellationToken cancellationToken = default);
}