namespace DmdStudios.Application.DTOs.Orders;

public class OrderDto
{
    public int Id { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public Guid UserId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public int DeliveryMethodId { get; set; }

    public string DeliveryMethodName { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string RecipientName { get; set; } = string.Empty;

    public string RecipientPhone { get; set; } = string.Empty;

    public string ShippingCity { get; set; } = string.Empty;

    public string ShippingAddress { get; set; } = string.Empty;

    public decimal Subtotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public string? CustomerNote { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public List<OrderItemDto> Items { get; set; } = new();

    public List<OrderStatusHistoryDto> StatusHistory { get; set; } = new();

    public int TotalItems => Items.Count;

    public long TotalQuantity => Items.Sum(x => (long)x.Quantity);
}