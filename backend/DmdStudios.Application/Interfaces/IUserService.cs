using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Users;

namespace DmdStudios.Application.Interfaces;

public interface IUserService
{
    Task<PagedResult<UserManagementDto>> GetAllAsync(
        UserQueryParams query,
        CancellationToken cancellationToken = default);

    Task<UserManagementDto> GetByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<UserManagementDto> GetMyProfileAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<UserManagementDto> UpdateProfileAsync(
        Guid userId,
        UpdateProfileRequest request,
        CancellationToken cancellationToken = default);

    Task ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default);

    Task<UserManagementDto> UpdateStatusAsync(
        Guid userId,
        Guid adminId,
        UpdateUserStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<UserManagementDto> UpdateRolesAsync(
        Guid userId,
        Guid adminId,
        UpdateUserRolesRequest request,
        CancellationToken cancellationToken = default);
}