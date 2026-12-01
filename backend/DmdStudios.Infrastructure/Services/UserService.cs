using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Users;
using DmdStudios.Application.Interfaces;
using DmdStudios.Infrastructure.Data;
using DmdStudios.Infrastructure.Identity;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;

    private readonly IValidator<UserQueryParams> _queryValidator;
    private readonly IValidator<UpdateProfileRequest> _profileValidator;
    private readonly IValidator<ChangePasswordRequest> _passwordValidator;
    private readonly IValidator<UpdateUserStatusRequest> _statusValidator;
    private readonly IValidator<UpdateUserRolesRequest> _rolesValidator;

    public UserService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        IValidator<UserQueryParams> queryValidator,
        IValidator<UpdateProfileRequest> profileValidator,
        IValidator<ChangePasswordRequest> passwordValidator,
        IValidator<UpdateUserStatusRequest> statusValidator,
        IValidator<UpdateUserRolesRequest> rolesValidator)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;

        _queryValidator = queryValidator;
        _profileValidator = profileValidator;
        _passwordValidator = passwordValidator;
        _statusValidator = statusValidator;
        _rolesValidator = rolesValidator;
    }
    private async Task<ApplicationUser> GetUserOrThrowAsync(
    Guid userId,
    CancellationToken cancellationToken)
{
    var user = await _context.Users
        .FirstOrDefaultAsync(
            x => x.Id == userId,
            cancellationToken);

    if (user is null)
    {
        throw new NotFoundException("User", userId);
    }

    return user;
}

private async Task<ApplicationUser> GetActiveUserAsync(
    Guid userId,
    CancellationToken cancellationToken)
{
    var user = await GetUserOrThrowAsync(
        userId,
        cancellationToken);

    if (!user.IsActive)
    {
        throw new ForbiddenException(
            "This user account is deactivated.");
    }

    return user;
}

private async Task<UserManagementDto> MapToDtoAsync(
    ApplicationUser user)
{
    var roles = await _userManager.GetRolesAsync(user);

    return new UserManagementDto
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email ?? string.Empty,
        PhoneNumber = user.PhoneNumber,
        EmailConfirmed = user.EmailConfirmed,
        IsActive = user.IsActive,
        IsLockedOut = user.LockoutEnabled &&
            user.LockoutEnd.HasValue &&
            user.LockoutEnd.Value > DateTimeOffset.UtcNow,
        LockoutEnd = user.LockoutEnd,
        CreatedAt = user.CreatedAt,
        Roles = roles
    };
}

private static void EnsureIdentitySucceeded(
    IdentityResult result)
{
    if (result.Succeeded)
    {
        return;
    }

    var errors = string.Join(
        "; ",
        result.Errors.Select(x => x.Description));

    throw new BadRequestException(errors);
}
public async Task<PagedResult<UserManagementDto>> GetAllAsync(
    UserQueryParams query,
    CancellationToken cancellationToken = default)
{
    await _queryValidator.ValidateAndThrowAsync(
        query,
        cancellationToken);

    var now = DateTimeOffset.UtcNow;

    var usersQuery = _context.Users.AsNoTracking();

    if (!string.IsNullOrWhiteSpace(query.Search))
    {
        var search = $"%{query.Search.Trim()}%";

        usersQuery = usersQuery.Where(x =>
            EF.Functions.ILike(x.FirstName, search) ||
            EF.Functions.ILike(x.LastName, search) ||
            EF.Functions.ILike(
                x.FirstName + " " + x.LastName, search) ||
            EF.Functions.ILike(x.Email ?? "", search));
    }

    if (!string.IsNullOrWhiteSpace(query.Role))
    {
        var normalizedRole = query.Role.Trim().ToUpperInvariant();

        usersQuery = usersQuery.Where(user =>
            _context.UserRoles.Any(userRole =>
                userRole.UserId == user.Id &&
                _context.Roles.Any(role =>
                    role.Id == userRole.RoleId &&
                    role.NormalizedName == normalizedRole)));
    }

    if (query.IsActive.HasValue)
    {
        usersQuery = usersQuery.Where(x =>
            x.IsActive == query.IsActive.Value);
    }

    if (query.IsLockedOut.HasValue)
    {
        usersQuery = usersQuery.Where(x =>
            (x.LockoutEnabled &&
             x.LockoutEnd.HasValue &&
             x.LockoutEnd.Value > now)
            == query.IsLockedOut.Value);
    }

    if (query.EmailConfirmed.HasValue)
    {
        usersQuery = usersQuery.Where(x =>
            x.EmailConfirmed == query.EmailConfirmed.Value);
    }

    if (query.FromDate.HasValue)
    {
        var fromDate = query.FromDate.Value.ToUniversalTime();

        usersQuery = usersQuery.Where(x =>
            x.CreatedAt >= fromDate);
    }

    if (query.ToDate.HasValue)
    {
        var toDate = query.ToDate.Value.ToUniversalTime();

        usersQuery = usersQuery.Where(x =>
            x.CreatedAt <= toDate);
    }

    var totalCount = await usersQuery.CountAsync(
        cancellationToken);

    var sortedQuery = query.SortBy.ToLowerInvariant() switch
    {
        "oldest" => usersQuery
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id),

        "name_asc" => usersQuery
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ThenBy(x => x.Id),

        "name_desc" => usersQuery
            .OrderByDescending(x => x.FirstName)
            .ThenByDescending(x => x.LastName)
            .ThenBy(x => x.Id),

        "email_asc" => usersQuery
            .OrderBy(x => x.Email)
            .ThenBy(x => x.Id),

        "email_desc" => usersQuery
            .OrderByDescending(x => x.Email)
            .ThenBy(x => x.Id),

        _ => usersQuery
            .OrderByDescending(x => x.CreatedAt)
            .ThenBy(x => x.Id)
    };

    var offset = (long)(query.PageNumber - 1) * query.PageSize;

    if (offset >= totalCount)
    {
        return new PagedResult<UserManagementDto>
        {
            Items = Array.Empty<UserManagementDto>(),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    var users = await sortedQuery
        .Skip((int)offset)
        .Take(query.PageSize)
        .ToListAsync(cancellationToken);

    var userIds = users.Select(x => x.Id).ToList();

    var userRoles = await (
        from userRole in _context.UserRoles.AsNoTracking()
        join role in _context.Roles.AsNoTracking()
            on userRole.RoleId equals role.Id
        where userIds.Contains(userRole.UserId)
        select new
        {
            userRole.UserId,
            RoleName = role.Name!
        })
        .ToListAsync(cancellationToken);

    var rolesLookup = userRoles.ToLookup(
        x => x.UserId,
        x => x.RoleName);

    var items = users.Select(user => new UserManagementDto
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email ?? string.Empty,
        PhoneNumber = user.PhoneNumber,
        EmailConfirmed = user.EmailConfirmed,
        IsActive = user.IsActive,
        IsLockedOut = user.LockoutEnabled &&
            user.LockoutEnd.HasValue &&
            user.LockoutEnd.Value > now,
        LockoutEnd = user.LockoutEnd,
        CreatedAt = user.CreatedAt,
        Roles = rolesLookup[user.Id]
            .OrderBy(role => role)
            .ToList()
    }).ToList();

    return new PagedResult<UserManagementDto>
    {
        Items = items,
        PageNumber = query.PageNumber,
        PageSize = query.PageSize,
        TotalCount = totalCount
    };
}
public async Task<UserManagementDto> GetByIdAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
{
    var user = await GetUserOrThrowAsync(
        userId,
        cancellationToken);

    return await MapToDtoAsync(user);
}
public async Task<UserManagementDto> GetMyProfileAsync(
    Guid userId,
    CancellationToken cancellationToken = default)
{
    var user = await GetActiveUserAsync(
        userId,
        cancellationToken);

    return await MapToDtoAsync(user);
}
public async Task<UserManagementDto> UpdateProfileAsync(
    Guid userId,
    UpdateProfileRequest request,
    CancellationToken cancellationToken = default)
{
    await _profileValidator.ValidateAndThrowAsync(
        request,
        cancellationToken);

    var user = await GetActiveUserAsync(
        userId,
        cancellationToken);

    user.FirstName = request.FirstName.Trim();
    user.LastName = request.LastName.Trim();

    var phoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
        ? null
        : request.PhoneNumber.Trim();

    if (user.PhoneNumber != phoneNumber)
    {
        user.PhoneNumber = phoneNumber;
        user.PhoneNumberConfirmed = false;
    }

    var result = await _userManager.UpdateAsync(user);

    EnsureIdentitySucceeded(result);

    return await MapToDtoAsync(user);
}
public async Task ChangePasswordAsync(
    Guid userId,
    ChangePasswordRequest request,
    CancellationToken cancellationToken = default)
{
    await _passwordValidator.ValidateAndThrowAsync(
        request,
        cancellationToken);

    var user = await GetActiveUserAsync(
        userId,
        cancellationToken);

    var result = await _userManager.ChangePasswordAsync(
        user,
        request.CurrentPassword,
        request.NewPassword);

    EnsureIdentitySucceeded(result);
}
public async Task<UserManagementDto> UpdateStatusAsync(
    Guid userId,
    Guid adminId,
    UpdateUserStatusRequest request,
    CancellationToken cancellationToken = default)
{
    await _statusValidator.ValidateAndThrowAsync(
        request,
        cancellationToken);

    var isActive = request.IsActive!.Value;

    await using var transaction =
        await _context.Database.BeginTransactionAsync(
            cancellationToken);

    await _context.Database.ExecuteSqlRawAsync(
        "SELECT pg_advisory_xact_lock(85020)",
        cancellationToken);

    var admin = await GetActiveUserAsync(
        adminId,
        cancellationToken);

    if (!await _userManager.IsInRoleAsync(admin, "Admin"))
    {
        throw new ForbiddenException(
            "Only administrators can update user status.");
    }

    var user = await GetUserOrThrowAsync(
        userId,
        cancellationToken);

    if (!isActive && userId == adminId)
    {
        throw new BadRequestException(
            "Administrators cannot deactivate their own accounts.");
    }

    if (user.IsActive == isActive)
    {
        await transaction.CommitAsync(cancellationToken);

        return await MapToDtoAsync(user);
    }

    if (!isActive &&
        await _userManager.IsInRoleAsync(user, "Admin"))
    {
        var activeAdminCount = await (
            from account in _context.Users
            join userRole in _context.UserRoles
                on account.Id equals userRole.UserId
            join role in _context.Roles
                on userRole.RoleId equals role.Id
            where account.IsActive &&
                  role.NormalizedName == "ADMIN"
            select account.Id)
            .Distinct()
            .CountAsync(cancellationToken);

        if (activeAdminCount <= 1)
        {
            throw new ConflictException(
                "The last active administrator cannot be deactivated.");
        }
    }

    user.IsActive = isActive;

    var result = await _userManager
        .UpdateSecurityStampAsync(user);

    EnsureIdentitySucceeded(result);

    await transaction.CommitAsync(cancellationToken);

    return await MapToDtoAsync(user);
}
public async Task<UserManagementDto> UpdateRolesAsync(
    Guid userId,
    Guid adminId,
    UpdateUserRolesRequest request,
    CancellationToken cancellationToken = default)
{
    await _rolesValidator.ValidateAndThrowAsync(
        request,
        cancellationToken);

    await using var transaction =
        await _context.Database.BeginTransactionAsync(
            cancellationToken);

    await _context.Database.ExecuteSqlRawAsync(
        "SELECT pg_advisory_xact_lock(85020)",
        cancellationToken);

    var admin = await GetActiveUserAsync(
        adminId,
        cancellationToken);

    if (!await _userManager.IsInRoleAsync(admin, "Admin"))
    {
        throw new ForbiddenException(
            "Only administrators can update user roles.");
    }

    var user = await GetUserOrThrowAsync(
        userId,
        cancellationToken);

    var requestedRoles = new List<string>();

    foreach (var roleName in request.Roles)
    {
        var role = await _roleManager.FindByNameAsync(roleName);

        if (role is null)
        {
            throw new BadRequestException(
                $"Role '{roleName}' does not exist.");
        }

        requestedRoles.Add(role.Name!);
    }

    var currentRoles = await _userManager.GetRolesAsync(user);

    var rolesToRemove = currentRoles
        .Except(requestedRoles, StringComparer.OrdinalIgnoreCase)
        .ToList();

    var rolesToAdd = requestedRoles
        .Except(currentRoles, StringComparer.OrdinalIgnoreCase)
        .ToList();

    if (rolesToRemove.Count == 0 && rolesToAdd.Count == 0)
    {
        await transaction.CommitAsync(cancellationToken);

        return await MapToDtoAsync(user);
    }

    if (user.IsActive &&
        rolesToRemove.Contains(
            "Admin",
            StringComparer.OrdinalIgnoreCase))
    {
        var activeAdminCount = await (
            from account in _context.Users
            join userRole in _context.UserRoles
                on account.Id equals userRole.UserId
            join role in _context.Roles
                on userRole.RoleId equals role.Id
            where account.IsActive &&
                  role.NormalizedName == "ADMIN"
            select account.Id)
            .Distinct()
            .CountAsync(cancellationToken);

        if (activeAdminCount <= 1)
        {
            throw new ConflictException(
                "The last active administrator cannot lose the Admin role.");
        }
    }

    if (rolesToAdd.Count > 0)
    {
        var addResult = await _userManager.AddToRolesAsync(
            user,
            rolesToAdd);

        EnsureIdentitySucceeded(addResult);
    }

    if (rolesToRemove.Count > 0)
    {
        var removeResult = await _userManager.RemoveFromRolesAsync(
            user,
            rolesToRemove);

        EnsureIdentitySucceeded(removeResult);
    }

    var stampResult = await _userManager
        .UpdateSecurityStampAsync(user);

    EnsureIdentitySucceeded(stampResult);

    await transaction.CommitAsync(cancellationToken);

    return await MapToDtoAsync(user);
}
}