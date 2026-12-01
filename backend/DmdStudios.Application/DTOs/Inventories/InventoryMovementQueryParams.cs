using DmdStudios.Application.Common.Models;

namespace DmdStudios.Application.DTOs.Inventories;

public class InventoryMovementQueryParams : PaginationParams
{
    public int? ProductId { get; set; }

    public Guid? UserId { get; set; }

    public int? OrderId { get; set; }

    public string? MovementType { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string SortBy { get; set; } = "newest";
}