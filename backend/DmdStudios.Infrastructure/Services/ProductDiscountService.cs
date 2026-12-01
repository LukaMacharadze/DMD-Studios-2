
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Promotions;
using DmdStudios.Application.Interfaces;
using DmdStudios.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class ProductDiscountService : IProductDiscountService
{
    private readonly ApplicationDbContext _context;

    public ProductDiscountService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProductDiscountDto> GetDiscountAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        var discounts = await GetDiscountsAsync(
            new[] { productId },
            cancellationToken);

        return discounts[productId];
    }

    public async Task<IReadOnlyDictionary<int, ProductDiscountDto>>
        GetDiscountsAsync(
            IEnumerable<int> productIds,
            CancellationToken cancellationToken = default)
    {
        var ids = productIds.Distinct().ToArray();

        if (ids.Any(id => id <= 0))
        {
            throw new BadRequestException(
                "Product IDs must be greater than zero.");
        }

        if (ids.Length == 0)
        {
            return new Dictionary<int, ProductDiscountDto>();
        }

        var now = DateTime.UtcNow;

        var products = await _context.Products
            .AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .Select(p => new
            {
                p.Id,
                p.Price
            })
            .ToListAsync(cancellationToken);

        var existingIds = products
            .Select(p => p.Id)
            .ToHashSet();

        foreach (var id in ids)
        {
            if (!existingIds.Contains(id))
            {
                throw new NotFoundException("Product", id);
            }
        }

        var activePromotions = await (
            from pp in _context.PromotionProducts.AsNoTracking()
            join promotion in _context.Promotions.AsNoTracking()
                on pp.PromotionId equals promotion.Id
            where ids.Contains(pp.ProductId)
                && promotion.IsActive
                && promotion.StartDate <= now
                && promotion.EndDate > now
            select new
            {
                pp.ProductId,
                PromotionId = promotion.Id,
                PromotionName = promotion.Name,
                promotion.DiscountPercentage
            })
            .ToListAsync(cancellationToken);

        var bestPromotions = activePromotions
            .GroupBy(p => p.ProductId)
            .ToDictionary(
                group => group.Key,
                group => group
                    .OrderByDescending(p => p.DiscountPercentage)
                    .ThenBy(p => p.PromotionId)
                    .First());

        var result = new Dictionary<int, ProductDiscountDto>();

        foreach (var product in products)
        {
            bestPromotions.TryGetValue(
                product.Id,
                out var promotion);

            var discountPercentage =
                promotion?.DiscountPercentage ?? 0m;

            var discountAmount = CalculateDiscountAmount(
                product.Price,
                discountPercentage);

            result[product.Id] = new ProductDiscountDto
            {
                ProductId = product.Id,
                PromotionId = promotion?.PromotionId,
                PromotionName = promotion?.PromotionName,
                OriginalPrice = product.Price,
                DiscountPercentage = discountPercentage,
                DiscountAmount = discountAmount,
                FinalPrice = product.Price - discountAmount
            };
        }

        return result;
    }

    public static decimal CalculateDiscountAmount(
        decimal originalPrice,
        decimal discountPercentage)
    {
        return Math.Round(
            originalPrice * discountPercentage / 100m,
            2,
            MidpointRounding.AwayFromZero);
    }
}
