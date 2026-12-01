namespace DmdStudios.Application.DTOs.Inventories;

public class StockOutRequest
{
    public int Quantity { get; set; }

    public string? Reason { get; set; }
}