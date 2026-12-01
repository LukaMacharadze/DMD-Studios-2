
namespace DmdStudios.Application.DTOs.Promotions;

public class PromotionProductDto
{
    public int Id { get; set; }

    public int PromotionId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductSlug { get; set; } = string.Empty;

    public string ProductSku { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public decimal OriginalPrice { get; set; }

    public decimal DiscountPercentage { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal DiscountedPrice { get; set; }

    public bool IsProductActive { get; set; }

    public DateTime AddedAt { get; set; }
}
