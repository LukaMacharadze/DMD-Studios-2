namespace DmdStudios.Application.DTOs.Inventories;

public class StockInRequest
{
    public int Quantity { get; set; }

    public string? Reason { get; set; }
}