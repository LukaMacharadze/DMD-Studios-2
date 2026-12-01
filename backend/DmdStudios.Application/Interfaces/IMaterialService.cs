using DmdStudios.Application.DTOs.Materials;

namespace DmdStudios.Application.Interfaces;

public interface IMaterialService
{
    Task<IReadOnlyList<MaterialDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<MaterialDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<MaterialDto> CreateAsync(
        CreateMaterialRequest request,
        CancellationToken cancellationToken = default);

    Task<MaterialDto> UpdateAsync(
        int id,
        UpdateMaterialRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}