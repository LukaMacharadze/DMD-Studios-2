
namespace DmdStudios.Infrastructure.Settings;

public class FileStorageSettings
{
    public const string SectionName = "FileStorage";

    public string UploadPath { get; set; } = "uploads/products";

    public long MaxFileSizeBytes { get; set; } = 5 * 1024 * 1024;

    public string[] AllowedExtensions { get; set; } =
    {
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    };
}
