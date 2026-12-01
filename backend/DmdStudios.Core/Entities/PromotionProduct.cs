namespace DmdStudios.Core.Entities;

public class PromotionProduct
{
    public int Id { get; set; }

    public int PromotionId { get; set; }

    public int ProductId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}