using DmdStudios.Application.Common.Models;

namespace DmdStudios.Application.DTOs.Products;

public class ProductQueryParams : PaginationParams
{
    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public int? MaterialId { get; set; }

    public int? ColorId { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public bool? IsFeatured { get; set; }

    public string SortBy { get; set; } = "newest";
}