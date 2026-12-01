using DmdStudios.Core.Enums;

namespace DmdStudios.Core.Entities;

public class InventoryMovement
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public Guid? UserId { get; set; }

    public int? OrderId { get; set; }

    public InventoryMovementType MovementType { get; set; }

    public int Quantity { get; set; }

    public int PreviousQuantity { get; set; }

    public int NewQuantity { get; set; }

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}