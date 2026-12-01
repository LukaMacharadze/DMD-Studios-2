
namespace DmdStudios.Application.DTOs.ProductSpecifications;

public class UpdateProductSpecificationRequest
{
    public string Name { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public string? Unit { get; set; }

    public int SortOrder { get; set; }
}
