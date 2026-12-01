
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/wishlist")]
[Authorize(Roles = "Customer")]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyWishlist(
        CancellationToken cancellationToken)
    {
        var result = await _wishlistService.GetMyWishlistAsync(
            GetCurrentUserId(), cancellationToken);

        return Ok(result);
    }

    [HttpPost("{productId:int}")]
    public async Task<IActionResult> AddItem(
        int productId,
        CancellationToken cancellationToken)
    {
        var result = await _wishlistService.AddItemAsync(
            GetCurrentUserId(), productId, cancellationToken);

        return Ok(result);
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> RemoveItem(
        int productId,
        CancellationToken cancellationToken)
    {
        var result = await _wishlistService.RemoveItemAsync(
            GetCurrentUserId(), productId, cancellationToken);

        return Ok(result);
    }

    [HttpDelete]
    public async Task<IActionResult> ClearWishlist(
        CancellationToken cancellationToken)
    {
        await _wishlistService.ClearWishlistAsync(
            GetCurrentUserId(), cancellationToken);

        return NoContent();
    }

    [HttpGet("check/{productId:int}")]
    public async Task<IActionResult> IsProductInWishlist(
        int productId,
        CancellationToken cancellationToken)
    {
        var result = await _wishlistService.IsProductInWishlistAsync(
            GetCurrentUserId(), productId, cancellationToken);

        return Ok(result);
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userId, out var id) ||
            id == Guid.Empty)
        {
            throw new DmdStudios.Application.Common.Exceptions
                .UnauthorizedException("Invalid user identity.");
        }

        return id;
    }
}
