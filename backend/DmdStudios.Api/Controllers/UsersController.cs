using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Users;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // GET: api/users/me
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile(
        CancellationToken cancellationToken)
    {
        var result = await _userService.GetMyProfileAsync(
            GetCurrentUserId(),
            cancellationToken);

        return Ok(result);
    }

    // PUT: api/users/me
    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateProfileAsync(
            GetCurrentUserId(),
            request,
            cancellationToken);

        return Ok(result);
    }

    // PUT: api/users/me/password
    [HttpPut("me/password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        await _userService.ChangePasswordAsync(
            GetCurrentUserId(),
            request,
            cancellationToken);

        return NoContent();
    }

    // GET: api/users
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll(
        [FromQuery] UserQueryParams query,
        CancellationToken cancellationToken)
    {
        var result = await _userService.GetAllAsync(
            query,
            cancellationToken);

        return Ok(result);
    }

    // GET: api/users/{id}
    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _userService.GetByIdAsync(
            id,
            cancellationToken);

        return Ok(result);
    }

    // PATCH: api/users/{id}/status
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateUserStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateStatusAsync(
            id,
            GetCurrentUserId(),
            request,
            cancellationToken);

        return Ok(result);
    }

    // PUT: api/users/{id}/roles
    [HttpPut("{id:guid}/roles")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateRoles(
        Guid id,
        [FromBody] UpdateUserRolesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _userService.UpdateRolesAsync(
            id,
            GetCurrentUserId(),
            request,
            cancellationToken);

        return Ok(result);
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userId, out var id))
        {
            throw new UnauthorizedException(
                "Invalid user identity.");
        }

        return id;
    }
}