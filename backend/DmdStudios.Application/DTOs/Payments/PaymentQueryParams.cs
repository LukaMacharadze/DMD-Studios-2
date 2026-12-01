using DmdStudios.Application.Common.Models;

namespace DmdStudios.Application.DTOs.Payments;

public class PaymentQueryParams : PaginationParams
{
    public string? Search { get; set; }

    public int? OrderId { get; set; }

    public Guid? UserId { get; set; }

    public string? PaymentMethod { get; set; }

    public string? Status { get; set; }

    public decimal? MinAmount { get; set; }

    public decimal? MaxAmount { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string SortBy { get; set; } = "newest";
}