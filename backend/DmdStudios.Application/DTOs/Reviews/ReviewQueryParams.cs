using DmdStudios.Application.Common.Models;

namespace DmdStudios.Application.DTOs.Reviews;

public class ReviewQueryParams : PaginationParams
{
    public string? Search { get; set; }

    public int? ProductId { get; set; }

    public Guid? UserId { get; set; }

    public int? Rating { get; set; }

    public bool? IsApproved { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string SortBy { get; set; } = "newest";
}