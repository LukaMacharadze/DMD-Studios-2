
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Promotions;

namespace DmdStudios.Application.Interfaces;

public interface IPromotionService
{
    Task<PagedResult<PromotionDto>> GetAllAsync(
        PromotionQueryParams query,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<PromotionDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<PromotionDto> CreateAsync(
        CreatePromotionRequest request,
        CancellationToken cancellationToken = default);

    Task<PromotionDto> UpdateAsync(
        int id,
        UpdatePromotionRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PromotionProductDto>> GetProductsAsync(
        int promotionId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<PromotionProductDto> AddProductAsync(
        int promotionId,
        AddPromotionProductRequest request,
        CancellationToken cancellationToken = default);

    Task RemoveProductAsync(
        int promotionId,
        int productId,
        CancellationToken cancellationToken = default);
}
