using DmdStudios.Application.Common.Models;

namespace DmdStudios.Application.DTOs.Orders;

public class OrderQueryParams : PaginationParams
{
    public string? Search { get; set; }

    public string? Status { get; set; }

    public Guid? UserId { get; set; }

    public int? DeliveryMethodId { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public decimal? MinTotalAmount { get; set; }

    public decimal? MaxTotalAmount { get; set; }

    public string SortBy { get; set; } = "newest";
}