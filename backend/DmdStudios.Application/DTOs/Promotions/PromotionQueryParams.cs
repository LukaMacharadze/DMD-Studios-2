
using DmdStudios.Application.Common.Models;

namespace DmdStudios.Application.DTOs.Promotions;

public class PromotionQueryParams : PaginationParams
{
    public string? Search { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsCurrentlyActive { get; set; }

    public int? ProductId { get; set; }

    public decimal? MinDiscountPercentage { get; set; }

    public decimal? MaxDiscountPercentage { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string SortBy { get; set; } = "newest";
}
