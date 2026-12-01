using DmdStudios.Application.DTOs.Brands;

namespace DmdStudios.Application.Interfaces;

public interface IBrandService
{
    Task<IReadOnlyList<BrandDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<BrandDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<BrandDto> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<BrandDto> CreateAsync(
        CreateBrandRequest request,
        CancellationToken cancellationToken = default);

    Task<BrandDto> UpdateAsync(
        int id,
        UpdateBrandRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}