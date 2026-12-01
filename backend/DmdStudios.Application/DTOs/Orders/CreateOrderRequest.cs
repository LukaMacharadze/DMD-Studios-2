namespace DmdStudios.Application.DTOs.Orders;

public class CreateOrderRequest
{
    public int DeliveryMethodId { get; set; }

    public string RecipientName { get; set; } = string.Empty;

    public string RecipientPhone { get; set; } = string.Empty;

    public string ShippingCity { get; set; } = string.Empty;

    public string ShippingAddress { get; set; } = string.Empty;

    public string? CustomerNote { get; set; }
}