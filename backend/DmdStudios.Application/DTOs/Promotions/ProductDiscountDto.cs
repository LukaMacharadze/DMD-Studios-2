
namespace DmdStudios.Application.DTOs.Promotions;

public class ProductDiscountDto
{
    public int ProductId { get; set; }

    public int? PromotionId { get; set; }

    public string? PromotionName { get; set; }

    public decimal OriginalPrice { get; set; }

    public decimal DiscountPercentage { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal FinalPrice { get; set; }

    public bool HasDiscount => DiscountPercentage > 0;
}
