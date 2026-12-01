
using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Wishlists;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class WishlistService : IWishlistService
{
    private readonly ApplicationDbContext _context;

    public WishlistService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<WishlistDto> GetMyWishlistAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        return await BuildWishlistDtoAsync(
            userId, cancellationToken);
    }

    public async Task<WishlistDto> AddItemAsync(
        Guid userId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        if (productId <= 0)
        {
            throw new BadRequestException(
                "Product ID must be greater than zero.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var users = await _context.Users
            .FromSqlInterpolated($"""
                SELECT *
                FROM "AspNetUsers"
                WHERE "Id" = {userId}
                FOR UPDATE
                """)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var user = users.SingleOrDefault();

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException(
                "User account is unavailable.");
        }

        var product = await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == productId,
                cancellationToken);

        if (product is null)
        {
            throw new NotFoundException(
                "Product", productId);
        }

        if (!product.IsActive)
        {
            throw new BadRequestException(
                "This product is currently unavailable.");
        }

        var alreadyExists = await _context.WishlistItems
            .AnyAsync(
                x => x.UserId == userId &&
                     x.ProductId == productId,
                cancellationToken);

        if (alreadyExists)
        {
            throw new ConflictException(
                "Product is already in your wishlist.");
        }

        var item = new WishlistItem
        {
            UserId = userId,
            ProductId = productId,
            CreatedAt = DateTime.UtcNow
        };

        _context.WishlistItems.Add(item);

        await _context.SaveChangesAsync(cancellationToken);

        var result = await BuildWishlistDtoAsync(
            userId, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<WishlistDto> RemoveItemAsync(
        Guid userId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        if (productId <= 0)
        {
            throw new BadRequestException(
                "Product ID must be greater than zero.");
        }

        var item = await _context.WishlistItems
            .FirstOrDefaultAsync(
                x => x.UserId == userId &&
                     x.ProductId == productId,
                cancellationToken);

        if (item is null)
        {
            throw new NotFoundException(
                "Wishlist item", productId);
        }

        _context.WishlistItems.Remove(item);

        await _context.SaveChangesAsync(cancellationToken);

        return await BuildWishlistDtoAsync(
            userId, cancellationToken);
    }

    public async Task ClearWishlistAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        var items = await _context.WishlistItems
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        if (items.Count == 0)
        {
            return;
        }

        _context.WishlistItems.RemoveRange(items);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> IsProductInWishlistAsync(
        Guid userId,
        int productId,
        CancellationToken cancellationToken = default)
    {
        ValidateUserId(userId);

        if (productId <= 0)
        {
            throw new BadRequestException(
                "Product ID must be greater than zero.");
        }

        return await _context.WishlistItems
            .AnyAsync(
                x => x.UserId == userId &&
                     x.ProductId == productId,
                cancellationToken);
    }

    private async Task<WishlistDto> BuildWishlistDtoAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var items = await (
            from item in _context.WishlistItems.AsNoTracking()

            join product in _context.Products.AsNoTracking()
                on item.ProductId equals product.Id

            where item.UserId == userId

            orderby item.CreatedAt descending, item.Id descending

            select new WishlistItemDto
            {
                Id = item.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                ProductSlug = product.Slug,
                ProductSku = product.SKU,

                ImageUrl = _context.ProductImages
                    .Where(x => x.ProductId == product.Id)
                    .OrderByDescending(x => x.IsPrimary)
                    .ThenBy(x => x.SortOrder)
                    .ThenBy(x => x.Id)
                    .Select(x => x.ImageUrl)
                    .FirstOrDefault(),

                Price = product.Price,
                IsActive = product.IsActive,
                AddedAt = item.CreatedAt
            }
        ).ToListAsync(cancellationToken);

        return new WishlistDto
        {
            Items = items
        };
    }

    private static void ValidateUserId(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new UnauthorizedException(
                "Invalid user identity.");
        }
    }
}
