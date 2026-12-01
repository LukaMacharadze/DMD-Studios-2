using System.IdentityModel.Tokens.Jwt;
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Carts;
using DmdStudios.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DmdStudios.Api.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart(
        CancellationToken cancellationToken)
    {
        var cart = await _cartService.GetCartAsync(
            GetCurrentUserId(),
            cancellationToken);

        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem(
        [FromBody] AddCartItemRequest request,
        CancellationToken cancellationToken)
    {
        var cart = await _cartService.AddItemAsync(
            GetCurrentUserId(),
            request,
            cancellationToken);

        return Ok(cart);
    }

    [HttpPut("items/{cartItemId:int}")]
    public async Task<IActionResult> UpdateItem(
        int cartItemId,
        [FromBody] UpdateCartItemRequest request,
        CancellationToken cancellationToken)
    {
        var cart = await _cartService.UpdateItemAsync(
            GetCurrentUserId(),
            cartItemId,
            request,
            cancellationToken);

        return Ok(cart);
    }

    [HttpDelete("items/{cartItemId:int}")]
    public async Task<IActionResult> RemoveItem(
        int cartItemId,
        CancellationToken cancellationToken)
    {
        var cart = await _cartService.RemoveItemAsync(
            GetCurrentUserId(),
            cartItemId,
            cancellationToken);

        return Ok(cart);
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart(
        CancellationToken cancellationToken)
    {
        var cart = await _cartService.ClearCartAsync(
            GetCurrentUserId(),
            cancellationToken);

        return Ok(cart);
    }

    private Guid GetCurrentUserId()
    {
        var userId = User
            .FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!Guid.TryParse(userId, out var parsedUserId) ||
            parsedUserId == Guid.Empty)
        {
            throw new UnauthorizedException(
                "Invalid user identity.");
        }

        return parsedUserId;
    }
}