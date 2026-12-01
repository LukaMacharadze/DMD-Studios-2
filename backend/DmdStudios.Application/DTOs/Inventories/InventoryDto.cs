namespace DmdStudios.Application.DTOs.Inventories;

public class InventoryDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductSku { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public int MinimumStock { get; set; }

    public bool IsLowStock => Quantity <= MinimumStock;

    public bool IsOutOfStock => Quantity == 0;

    public DateTime UpdatedAt { get; set; }
}