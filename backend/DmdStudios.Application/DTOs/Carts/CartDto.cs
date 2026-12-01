namespace DmdStudios.Application.DTOs.Carts;

public class CartDto
{
    public int Id { get; set; }

    public Guid UserId { get; set; }

    public List<CartItemDto> Items { get; set; } = new();

    public int TotalItems => Items.Count;

    public long TotalQuantity => Items.Sum(x => (long)x.Quantity);

    
public decimal Subtotal =>
    Items.Sum(x => x.UnitPrice * x.Quantity);

public decimal DiscountAmount =>
    Items.Sum(x => x.TotalDiscountAmount);

public decimal TotalAmount =>
    Subtotal - DiscountAmount;


    public bool HasUnavailableItems =>
        Items.Any(x => !x.IsAvailable);

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}