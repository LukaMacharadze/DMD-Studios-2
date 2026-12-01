namespace DmdStudios.Application.DTOs.Inventories;

public class ProductAvailabilityDto
{
    public int ProductId { get; set; }

    public int AvailableQuantity { get; set; }

    public bool IsInStock { get; set; }

    public bool IsLowStock { get; set; }

    public bool IsOutOfStock { get; set; }
}