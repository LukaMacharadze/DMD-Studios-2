
namespace DmdStudios.Application.DTOs.Promotions;

public class PromotionDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal DiscountPercentage { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? BannerUrl { get; set; }

    public bool IsActive { get; set; }

    public bool IsCurrentlyActive { get; set; }

    public int TotalProducts { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
