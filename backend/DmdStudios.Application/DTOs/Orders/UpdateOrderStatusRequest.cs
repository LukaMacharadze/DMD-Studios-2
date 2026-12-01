namespace DmdStudios.Application.DTOs.Orders;

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;

    public string? Comment { get; set; }
}