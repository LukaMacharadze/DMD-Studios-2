
namespace DmdStudios.Application.DTOs.ProductImages;

public class UpdateProductImageRequest
{
    public string? AltText { get; set; }

    public bool IsPrimary { get; set; }

    public int SortOrder { get; set; }
}
