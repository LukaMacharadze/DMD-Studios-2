using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Products;

namespace DmdStudios.Application.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetAllAsync(
        ProductQueryParams queryParams,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<ProductDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<ProductDto> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default);

    Task<ProductDto> UpdateAsync(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}