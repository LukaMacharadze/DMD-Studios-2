namespace DmdStudios.Application.DTOs.Carts;

public class CartItemDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductSlug { get; set; } = string.Empty;

    public string ProductSku { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public decimal UnitPrice { get; set; }

public int? PromotionId { get; set; }

public string? PromotionName { get; set; }

public decimal DiscountPercentage { get; set; }

public decimal UnitDiscountAmount { get; set; }

public decimal FinalUnitPrice => UnitPrice - UnitDiscountAmount;

public decimal TotalDiscountAmount => UnitDiscountAmount * Quantity;

public bool HasDiscount => DiscountPercentage > 0;


    public int Quantity { get; set; }

    public int AvailableStock { get; set; }

    public bool IsProductActive { get; set; }

    public bool IsAvailable =>
        IsProductActive &&
        Quantity > 0 &&
        AvailableStock >= Quantity;

    public decimal TotalPrice => FinalUnitPrice * Quantity;

    public DateTime AddedAt { get; set; }
}