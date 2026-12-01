namespace DmdStudios.Application.DTOs.Inventories;

public class StockAdjustmentRequest
{
    public int? NewQuantity { get; set; }

    public string Reason { get; set; } = string.Empty;
}