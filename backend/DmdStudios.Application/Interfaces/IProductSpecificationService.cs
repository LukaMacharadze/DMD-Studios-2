
using DmdStudios.Application.DTOs.ProductSpecifications;

namespace DmdStudios.Application.Interfaces;

public interface IProductSpecificationService
{
    Task<IReadOnlyList<ProductSpecificationDto>> GetAllAsync(
        int productId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<ProductSpecificationDto> GetByIdAsync(
        int productId,
        int specificationId,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<ProductSpecificationDto> CreateAsync(
        int productId,
        CreateProductSpecificationRequest request,
        CancellationToken cancellationToken = default);

    Task<ProductSpecificationDto> UpdateAsync(
        int productId,
        int specificationId,
        UpdateProductSpecificationRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int productId,
        int specificationId,
        CancellationToken cancellationToken = default);
}
