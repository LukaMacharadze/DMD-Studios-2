using DmdStudios.Application.DTOs.Carts;

namespace DmdStudios.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<CartDto> AddItemAsync(
        Guid userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken = default);

    Task<CartDto> UpdateItemAsync(
        Guid userId,
        int cartItemId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default);

    Task<CartDto> RemoveItemAsync(
        Guid userId,
        int cartItemId,
        CancellationToken cancellationToken = default);

    Task<CartDto> ClearCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}