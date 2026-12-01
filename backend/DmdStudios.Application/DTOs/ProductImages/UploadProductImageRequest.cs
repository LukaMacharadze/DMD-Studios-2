
namespace DmdStudios.Application.DTOs.ProductImages;

public class UploadProductImageRequest
{
    public string? AltText { get; set; }

    public bool IsPrimary { get; set; } = false;

    public int SortOrder { get; set; } = 0;
}
