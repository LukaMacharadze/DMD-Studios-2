using DmdStudios.Application.DTOs.Wishlists;
namespace DmdStudios.Application.Interfaces;

public interface IWishlistService
{
    Task<WishlistDto> GetMyWishlistAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<WishlistDto> AddItemAsync(
        Guid userId,
        int productId,
        CancellationToken cancellationToken = default);

    Task<WishlistDto> RemoveItemAsync(
        Guid userId,
        int productId,
        CancellationToken cancellationToken = default);

    Task ClearWishlistAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<bool> IsProductInWishlistAsync(
        Guid userId,
        int productId,
        CancellationToken cancellationToken = default);
}
