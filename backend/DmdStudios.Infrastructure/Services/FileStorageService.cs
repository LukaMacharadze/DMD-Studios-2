
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.Interfaces;
using DmdStudios.Infrastructure.Settings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using SkiaSharp;

namespace DmdStudios.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly FileStorageSettings _settings;
    private readonly string _uploadDirectory;
    private readonly string _urlPrefix;

    public FileStorageService(
        IWebHostEnvironment environment,
        IOptions<FileStorageSettings> options)
    {
        _settings = options.Value;

        var webRoot = Path.GetFullPath(
            environment.WebRootPath
            ?? Path.Combine(environment.ContentRootPath, "wwwroot"));

        var relativePath = _settings.UploadPath
            .Replace('\\', '/')
            .Trim('/');

        _uploadDirectory = Path.GetFullPath(
            Path.Combine(webRoot, relativePath));

        var rootPrefix = Path.TrimEndingDirectorySeparator(webRoot)
            + Path.DirectorySeparatorChar;

        if (!_uploadDirectory.StartsWith(
            rootPrefix,
            StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Invalid upload directory.");
        }

        if (_settings.MaxFileSizeBytes <= 0)
        {
            throw new InvalidOperationException(
                "Invalid maximum file size.");
        }

        _urlPrefix = "/" + relativePath + "/";
    }

    public async Task<string> SaveImageAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName)
            .ToLowerInvariant();

        if (!_settings.AllowedExtensions.Contains(
            extension,
            StringComparer.OrdinalIgnoreCase))
        {
            throw new BadRequestException(
                "Unsupported image extension.");
        }

        using var memoryStream = new MemoryStream();

        var buffer = new byte[81920];
        long totalBytes = 0;

        while (true)
        {
            var bytesRead = await fileStream.ReadAsync(
                buffer.AsMemory(),
                cancellationToken);

            if (bytesRead == 0)
                break;

            totalBytes += bytesRead;

            if (totalBytes > _settings.MaxFileSizeBytes)
            {
                throw new BadRequestException(
                    "Image exceeds the maximum allowed file size.");
            }

            await memoryStream.WriteAsync(
                buffer.AsMemory(0, bytesRead),
                cancellationToken);
        }

        if (totalBytes == 0)
        {
            throw new BadRequestException(
                "Image file is empty.");
        }

        var imageBytes = memoryStream.ToArray();

        if (!HasValidSignature(imageBytes, extension))
        {
            throw new BadRequestException(
                "File content does not match the image format.");
        }

        ValidateImageContent(imageBytes, extension);

        cancellationToken.ThrowIfCancellationRequested();

        Directory.CreateDirectory(_uploadDirectory);

        var storedFileName =
            $"{Guid.NewGuid():N}{extension}";

        var filePath = Path.Combine(
            _uploadDirectory,
            storedFileName);

        var fileCreated = false;

        try
        {
            await using var outputStream = new FileStream(
                filePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                81920,
                useAsync: true);

            fileCreated = true;

            await outputStream.WriteAsync(
                imageBytes.AsMemory(),
                cancellationToken);
        }
        catch
        {
            if (fileCreated)
                File.Delete(filePath);

            throw;
        }

        return _urlPrefix + storedFileName;
    }

    public Task DeleteImageAsync(
        string imageUrl,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var filePath = ResolveImagePath(imageUrl);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return Task.CompletedTask;
    }

    public bool ImageExists(string imageUrl)
    {
        var filePath = ResolveImagePath(imageUrl);

        return File.Exists(filePath);
    }

    private string ResolveImagePath(string imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl)
            || !imageUrl.StartsWith(
                _urlPrefix,
                StringComparison.Ordinal))
        {
            throw new BadRequestException(
                "Invalid image URL.");
        }

        var fileName = imageUrl[_urlPrefix.Length..];

        if (fileName.Contains('/')
            || fileName.Contains('\\'))
        {
            throw new BadRequestException(
                "Invalid image file name.");
        }

        var extension = Path.GetExtension(fileName);

        if (!_settings.AllowedExtensions.Contains(
                extension,
                StringComparer.OrdinalIgnoreCase)
            || !Guid.TryParseExact(
                Path.GetFileNameWithoutExtension(fileName),
                "N",
                out _))
        {
            throw new BadRequestException(
                "Invalid stored image file name.");
        }

        return Path.Combine(_uploadDirectory, fileName);
    }

    private static void ValidateImageContent(
        byte[] imageBytes,
        string extension)
    {
        using var data = SKData.CreateCopy(imageBytes);
        using var codec = SKCodec.Create(data);

        if (codec is null)
        {
            throw new BadRequestException(
                "Invalid or corrupted image.");
        }

        var expectedFormat = extension switch
        {
            ".jpg" or ".jpeg" => SKEncodedImageFormat.Jpeg,
            ".png" => SKEncodedImageFormat.Png,
            ".webp" => SKEncodedImageFormat.Webp,

            _ => throw new BadRequestException(
                "Unsupported image format.")
        };

        if (codec.EncodedFormat != expectedFormat)
        {
            throw new BadRequestException(
                "Image format does not match its extension.");
        }

        var width = codec.Info.Width;
        var height = codec.Info.Height;

        const int maxDimension = 6000;
        const long maxPixels = 20_000_000;

        if (width <= 0
            || height <= 0
            || width > maxDimension
            || height > maxDimension
            || (long)width * height > maxPixels)
        {
            throw new BadRequestException(
                "Image dimensions exceed the allowed limits.");
        }

        if (codec.FrameCount > 1)
        {
            throw new BadRequestException(
                "Animated images are not supported.");
        }

        var imageInfo = new SKImageInfo(
            width,
            height,
            SKColorType.Rgba8888,
            SKAlphaType.Premul);

        using var bitmap = new SKBitmap(imageInfo);

        var result = codec.GetPixels(
            imageInfo,
            bitmap.GetPixels());

        if (result != SKCodecResult.Success)
        {
            throw new BadRequestException(
                "Image could not be decoded successfully.");
        }
    }

    private static bool HasValidSignature(
        byte[] bytes,
        string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" =>
                bytes.Length >= 3
                && bytes[0] == 0xFF
                && bytes[1] == 0xD8
                && bytes[2] == 0xFF,

            ".png" =>
                bytes.Length >= 8
                && bytes[0] == 0x89
                && bytes[1] == 0x50
                && bytes[2] == 0x4E
                && bytes[3] == 0x47
                && bytes[4] == 0x0D
                && bytes[5] == 0x0A
                && bytes[6] == 0x1A
                && bytes[7] == 0x0A,

            ".webp" =>
                bytes.Length >= 12
                && bytes[0] == 0x52
                && bytes[1] == 0x49
                && bytes[2] == 0x46
                && bytes[3] == 0x46
                && bytes[8] == 0x57
                && bytes[9] == 0x45
                && bytes[10] == 0x42
                && bytes[11] == 0x50,

            _ => false
        };
    }
}
