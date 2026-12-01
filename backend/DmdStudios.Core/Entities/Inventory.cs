namespace DmdStudios.Core.Entities;

public class Inventory
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public int MinimumStock { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}