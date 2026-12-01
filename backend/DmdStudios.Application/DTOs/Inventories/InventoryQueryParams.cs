using DmdStudios.Application.Common.Models;

namespace DmdStudios.Application.DTOs.Inventories;

public class InventoryQueryParams : PaginationParams
{
    public string? Search { get; set; }

    public bool? IsLowStock { get; set; }

    public bool? IsOutOfStock { get; set; }

    public string SortBy { get; set; } = "name_asc";
}