using DmdStudios.Application.DTOs.ProductImages;
using DmdStudios.Application.DTOs.ProductSpecifications;
namespace DmdStudios.Application.DTOs.Products;

public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

public int? PromotionId { get; set; }

public string? PromotionName { get; set; }

public decimal DiscountPercentage { get; set; }

public decimal DiscountAmount { get; set; }

public decimal FinalPrice { get; set; }

public bool HasDiscount => DiscountPercentage > 0;


    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public int? BrandId { get; set; }

    public string? BrandName { get; set; }

    public int? MaterialId { get; set; }

    public string? MaterialName { get; set; }

    public int? ColorId { get; set; }

    public string? ColorName { get; set; }

    public string? HexCode { get; set; }

    public bool IsActive { get; set; }

    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? PrimaryImageUrl { get; set; }

public List<ProductImageDto> Images { get; set; } = new();

public List<ProductSpecificationDto> Specifications { get; set; } = new();
}