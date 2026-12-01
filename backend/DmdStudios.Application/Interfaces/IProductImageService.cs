
using DmdStudios.Application.DTOs.ProductImages;

namespace DmdStudios.Application.Interfaces;

public interface IProductImageService
{
    Task<IReadOnlyList<ProductImageDto>> GetAllAsync(
        int productId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<ProductImageDto> GetByIdAsync(
        int productId,
        int imageId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<ProductImageDto> UploadAsync(
        int productId,
        Stream fileStream,
        string fileName,
        string contentType,
        UploadProductImageRequest request,
        CancellationToken cancellationToken = default);

    Task<ProductImageDto> UpdateAsync(
        int productId,
        int imageId,
        UpdateProductImageRequest request,
        CancellationToken cancellationToken = default);

    Task<ProductImageDto> SetPrimaryAsync(
        int productId,
        int imageId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int productId,
        int imageId,
        CancellationToken cancellationToken = default);
}
