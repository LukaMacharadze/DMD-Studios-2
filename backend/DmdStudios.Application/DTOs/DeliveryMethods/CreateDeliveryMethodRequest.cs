namespace DmdStudios.Application.DTOs.DeliveryMethods;

public class CreateDeliveryMethodRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int EstimatedMinDays { get; set; }

    public int EstimatedMaxDays { get; set; }

    public bool IsActive { get; set; } = true;
}