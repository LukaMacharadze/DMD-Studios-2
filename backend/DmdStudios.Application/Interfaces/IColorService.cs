using DmdStudios.Application.DTOs.Colors;

namespace DmdStudios.Application.Interfaces;

public interface IColorService
{
    Task<IReadOnlyList<ColorDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<ColorDto> GetByIdAsync(
        int id,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<ColorDto> CreateAsync(
        CreateColorRequest request,
        CancellationToken cancellationToken = default);

    Task<ColorDto> UpdateAsync(
        int id,
        UpdateColorRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}