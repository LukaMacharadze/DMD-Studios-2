using DmdStudios.Application.Common.Models;

namespace DmdStudios.Application.DTOs.Users;

public class UserQueryParams : PaginationParams
{
    public string? Search { get; set; }

    public string? Role { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsLockedOut { get; set; }

    public bool? EmailConfirmed { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public string SortBy { get; set; } = "newest";
}