
using DmdStudios.Application.DTOs.Promotions;

namespace DmdStudios.Application.Interfaces;

public interface IProductDiscountService
{
    Task<ProductDiscountDto> GetDiscountAsync(
        int productId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<int, ProductDiscountDto>> GetDiscountsAsync(
        IEnumerable<int> productIds,
        CancellationToken cancellationToken = default);
}
