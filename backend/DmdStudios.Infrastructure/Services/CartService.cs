using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.DTOs.Carts;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;
    private readonly IProductDiscountService _discountService;

    private readonly IValidator<AddCartItemRequest>
        _addValidator;

    private readonly IValidator<UpdateCartItemRequest>
        _updateValidator;

    public CartService(
        ApplicationDbContext context,
        IValidator<AddCartItemRequest> addValidator,
        IValidator<UpdateCartItemRequest> updateValidator,
        IProductDiscountService discountService)
    {
        _context = context;
        _addValidator = addValidator;
        _updateValidator = updateValidator;
        _discountService = discountService;
    }

    public async Task<CartDto> GetCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var cart = await GetOrCreateCartAsync(
            userId, cancellationToken);

        var result = await BuildCartDtoAsync(
            cart.Id, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<CartDto> AddItemAsync(
        Guid userId,
        AddCartItemRequest request,
        CancellationToken cancellationToken = default)
    {
        await _addValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var cart = await GetOrCreateCartAsync(
            userId, cancellationToken);

        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(
                x => x.CartId == cart.Id &&
                     x.ProductId == request.ProductId,
                cancellationToken);

        var newQuantity =
            (long)(existingItem?.Quantity ?? 0) +
            request.Quantity;

        if (newQuantity > int.MaxValue)
        {
            throw new BadRequestException(
                "Requested quantity is too large.");
        }

        await ValidateProductAvailabilityAsync(
            request.ProductId,
            (int)newQuantity,
            cancellationToken);

        if (existingItem is null)
        {
            var cartItem = new CartItem
            {
                CartId = cart.Id,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                AddedAt = DateTime.UtcNow
            };

            _context.CartItems.Add(cartItem);
        }
        else
        {
            existingItem.Quantity = (int)newQuantity;
        }

        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var result = await BuildCartDtoAsync(
            cart.Id, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<CartDto> UpdateItemAsync(
        Guid userId,
        int cartItemId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var cart = await GetOrCreateCartAsync(
            userId, cancellationToken);

        var item = await _context.CartItems
            .FirstOrDefaultAsync(
                x => x.Id == cartItemId &&
                     x.CartId == cart.Id,
                cancellationToken);

        if (item is null)
        {
            throw new NotFoundException(
                "Cart item", cartItemId);
        }

        await ValidateProductAvailabilityAsync(
            item.ProductId,
            request.Quantity,
            cancellationToken);

        if (item.Quantity != request.Quantity)
        {
            item.Quantity = request.Quantity;
            cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        var result = await BuildCartDtoAsync(
            cart.Id, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<CartDto> RemoveItemAsync(
        Guid userId,
        int cartItemId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var cart = await GetOrCreateCartAsync(
            userId, cancellationToken);

        var item = await _context.CartItems
            .FirstOrDefaultAsync(
                x => x.Id == cartItemId &&
                     x.CartId == cart.Id,
                cancellationToken);

        if (item is null)
        {
            throw new NotFoundException(
                "Cart item", cartItemId);
        }

        _context.CartItems.Remove(item);

        cart.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var result = await BuildCartDtoAsync(
            cart.Id, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    public async Task<CartDto> ClearCartAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var cart = await GetOrCreateCartAsync(
            userId, cancellationToken);

        var items = await _context.CartItems
            .Where(x => x.CartId == cart.Id)
            .ToListAsync(cancellationToken);

        if (items.Count > 0)
        {
            _context.CartItems.RemoveRange(items);

            cart.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(
                cancellationToken);
        }

        var result = await BuildCartDtoAsync(
            cart.Id, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }

    private async Task<Cart> GetOrCreateCartAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException(
                "An active transaction is required.");
        }

        if (userId == Guid.Empty)
        {
            throw new UnauthorizedException(
                "Invalid user identity.");
        }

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

        var cart = await _context.Carts
            .FirstOrDefaultAsync(
                x => x.UserId == userId,
                cancellationToken);

        if (cart is not null)
        {
            return cart;
        }

        var now = DateTime.UtcNow;

        cart = new Cart
        {
            UserId = userId,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.Carts.Add(cart);

        await _context.SaveChangesAsync(cancellationToken);

        return cart;
    }

    private async Task ValidateProductAvailabilityAsync(
        int productId,
        int quantity,
        CancellationToken cancellationToken)
    {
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

        var activeCategoryIds =
            await GetActiveCategoryIdsAsync(
                cancellationToken);

        if (!product.IsActive ||
            !activeCategoryIds.Contains(product.CategoryId))
        {
            throw new BadRequestException(
                "This product is currently unavailable.");
        }

        var availableStock = await _context.Inventories
            .AsNoTracking()
            .Where(x => x.ProductId == productId)
            .Select(x => (int?)x.Quantity)
            .FirstOrDefaultAsync(cancellationToken) ?? 0;

        if (quantity > availableStock)
        {
            throw new ConflictException(
                $"Insufficient stock. " +
                $"Available quantity: {availableStock}.");
        }
    }

    private async Task<CartDto> BuildCartDtoAsync(
        int cartId,
        CancellationToken cancellationToken)
    {
        var cart = await _context.Carts
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == cartId,
                cancellationToken);

        if (cart is null)
        {
            throw new NotFoundException(
                "Cart", cartId);
        }

        var activeCategoryIds =
            await GetActiveCategoryIdsAsync(
                cancellationToken);

        var items = await (
            from item in _context.CartItems.AsNoTracking()

            join product in _context.Products.AsNoTracking()
                on item.ProductId equals product.Id

            join inventory in
                _context.Inventories.AsNoTracking()
                on product.Id equals inventory.ProductId
                into inventoryGroup

            from inventory in inventoryGroup.DefaultIfEmpty()

            where item.CartId == cartId

            orderby item.AddedAt, item.Id

            select new CartItemDto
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

                UnitPrice = product.Price,
                Quantity = item.Quantity,

                AvailableStock = inventory == null
                    ? 0
                    : inventory.Quantity,

                IsProductActive =
                    product.IsActive &&
                    activeCategoryIds.Contains(
                        product.CategoryId),

                AddedAt = item.AddedAt
            }
        ).ToListAsync(cancellationToken);

        var discounts = await _discountService.GetDiscountsAsync(
            items.Select(item => item.ProductId),
            cancellationToken);

        foreach (var item in items)
        {
            var discount = discounts[item.ProductId];

            item.UnitPrice = discount.OriginalPrice;
            item.PromotionId = discount.PromotionId;
            item.PromotionName = discount.PromotionName;
            item.DiscountPercentage = discount.DiscountPercentage;
            item.UnitDiscountAmount = discount.DiscountAmount;
        }

        return new CartDto
        {
            Id = cart.Id,
            UserId = cart.UserId,
            Items = items,
            CreatedAt = cart.CreatedAt,
            UpdatedAt = cart.UpdatedAt
        };
    }

    private async Task<HashSet<int>> GetActiveCategoryIdsAsync(
        CancellationToken cancellationToken)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Select(x => new
            {
                x.Id,
                x.ParentId,
                x.IsActive
            })
            .ToListAsync(cancellationToken);

        var categoryMap =
            categories.ToDictionary(x => x.Id);

        var activeCategoryIds = new HashSet<int>();

        foreach (var category in categories)
        {
            var visited = new HashSet<int>();

            int? currentId = category.Id;

            var isActive = true;

            while (currentId.HasValue)
            {
                if (!visited.Add(currentId.Value) ||
                    !categoryMap.TryGetValue(
                        currentId.Value, out var current) ||
                    !current.IsActive)
                {
                    isActive = false;
                    break;
                }

                currentId = current.ParentId;
            }

            if (isActive)
            {
                activeCategoryIds.Add(category.Id);
            }
        }

        return activeCategoryIds;
    }
}
