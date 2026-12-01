
namespace DmdStudios.Application.DTOs.Promotions;

public class CreatePromotionRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal DiscountPercentage { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? BannerUrl { get; set; }

    public bool IsActive { get; set; } = true;
}
