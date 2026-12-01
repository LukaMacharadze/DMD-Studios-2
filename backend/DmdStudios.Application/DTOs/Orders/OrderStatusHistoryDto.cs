namespace DmdStudios.Application.DTOs.Orders;

public class OrderStatusHistoryDto
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public Guid? ChangedByUserId { get; set; }

    public string? ChangedByUserName { get; set; }

    public string? PreviousStatus { get; set; }

    public string NewStatus { get; set; } = string.Empty;

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
}