using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Orders;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Core.Enums;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly OrderInventoryService _orderInventoryService;
    private readonly IProductDiscountService _discountService;

    private readonly IValidator<CreateOrderRequest>
        _createValidator;

    private readonly IValidator<UpdateOrderStatusRequest>
        _updateStatusValidator;

    private readonly IValidator<OrderQueryParams>
        _queryValidator;

    public OrderService(
        ApplicationDbContext context,
        IValidator<CreateOrderRequest> createValidator,
        IValidator<UpdateOrderStatusRequest> updateStatusValidator,
        IValidator<OrderQueryParams> queryValidator,
        OrderInventoryService orderInventoryService,
        IProductDiscountService discountService)
    {
        _context = context;
        _createValidator = createValidator;
        _updateStatusValidator = updateStatusValidator;
        _queryValidator = queryValidator;
        _orderInventoryService = orderInventoryService;
        _discountService = discountService;
    }
    public async Task<OrderDto> CreateAsync(
    Guid userId,
    CreateOrderRequest request,
    CancellationToken cancellationToken = default)
{
    await _createValidator.ValidateAndThrowAsync(
        request,
        cancellationToken);

    await using var transaction =
        await _context.Database.BeginTransactionAsync(
            cancellationToken);

    await LockCustomerAsync(userId, cancellationToken);

    var cart = await _context.Carts
        .SingleOrDefaultAsync(
            x => x.UserId == userId,
            cancellationToken);

    if (cart is null)
    {
        throw new BadRequestException("Cart is empty.");
    }

    var cartItems = await _context.CartItems
        .Where(x => x.CartId == cart.Id)
        .OrderBy(x => x.ProductId)
        .ToListAsync(cancellationToken);

    if (cartItems.Count == 0)
    {
        throw new BadRequestException("Cart is empty.");
    }

    var deliveryMethod = await _context.DeliveryMethods
        .AsNoTracking()
        .SingleOrDefaultAsync(
            x => x.Id == request.DeliveryMethodId,
            cancellationToken);

    if (deliveryMethod is null)
    {
        throw new NotFoundException(
            "Delivery method",
            request.DeliveryMethodId);
    }

    if (!deliveryMethod.IsActive)
    {
        throw new BadRequestException(
            "Selected delivery method is unavailable.");
    }

    var now = DateTime.UtcNow;

    var order = new Order
    {
        OrderNumber = GenerateOrderNumber(now),
        UserId = userId,
        DeliveryMethodId = deliveryMethod.Id,
        Status = OrderStatus.Pending,

        RecipientName = request.RecipientName.Trim(),
        RecipientPhone = request.RecipientPhone.Trim(),
        ShippingCity = request.ShippingCity.Trim(),
        ShippingAddress = request.ShippingAddress.Trim(),

        CustomerNote = string.IsNullOrWhiteSpace(
            request.CustomerNote)
                ? null
                : request.CustomerNote.Trim(),

        DeliveryFee = deliveryMethod.Price,
        DiscountAmount = 0m,
        TaxAmount = 0m,
        CreatedAt = now
    };

    var discounts = await _discountService.GetDiscountsAsync(
        cartItems.Select(x => x.ProductId),
        cancellationToken);

    var orderItems = new List<OrderItem>();
    var inventoryMovements = new List<InventoryMovement>();

    foreach (var cartItem in cartItems)
    {
        var product = await _context.Products
            .AsNoTracking()
            .SingleOrDefaultAsync(
                x => x.Id == cartItem.ProductId,
                cancellationToken);

        if (product is null)
        {
            throw new NotFoundException(
                "Product",
                cartItem.ProductId);
        }

        if (!product.IsActive ||
            !await IsCategoryActiveAsync(
                product.CategoryId,
                cancellationToken))
        {
            throw new BadRequestException(
                $"Product '{product.Name}' is unavailable.");
        }

        if (cartItem.Quantity <= 0)
        {
            throw new BadRequestException(
                "Invalid cart item quantity.");
        }

        var inventory = await LockInventoryAsync(
            product.Id,
            cancellationToken);

        if (inventory.Quantity < cartItem.Quantity)
        {
            throw new ConflictException(
                $"Insufficient stock for '{product.Name}'. " +
                $"Available: {inventory.Quantity}.");
        }

        var discount = discounts[product.Id];
        var lineSubtotal = discount.OriginalPrice * cartItem.Quantity;
        var lineDiscount = discount.DiscountAmount * cartItem.Quantity;
        var lineTotal = lineSubtotal - lineDiscount;

        const decimal maxLineMoneyValue = 9999999999999999.99m;

        if (lineSubtotal > maxLineMoneyValue)
        {
            throw new BadRequestException(
                "Order item subtotal exceeds the supported amount.");
        }

        var orderItem = new OrderItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            ProductSku = product.SKU,
            UnitPrice = discount.OriginalPrice,
            Quantity = cartItem.Quantity,
            DiscountAmount = lineDiscount,
            TotalPrice = lineTotal
        };

        orderItems.Add(orderItem);

        var previousQuantity = inventory.Quantity;

        inventory.Quantity -= cartItem.Quantity;
        inventory.UpdatedAt = now;

        inventoryMovements.Add(new InventoryMovement
        {
            InventoryId = inventory.Id,
            UserId = userId,
            MovementType = InventoryMovementType.StockOut,
            Quantity = cartItem.Quantity,
            PreviousQuantity = previousQuantity,
            NewQuantity = inventory.Quantity,
            Reason = $"Order {order.OrderNumber}",
            CreatedAt = now
        });
    }

    order.Subtotal = orderItems.Sum(x => x.UnitPrice * x.Quantity);
    order.DiscountAmount = orderItems.Sum(x => x.DiscountAmount);

    order.TotalAmount =
        order.Subtotal
        - order.DiscountAmount
        + order.DeliveryFee
        + order.TaxAmount;

    const decimal maxMoneyValue = 9999999999999999.99m;

    if (order.Subtotal > maxMoneyValue ||
        order.DiscountAmount > maxMoneyValue ||
        order.TotalAmount > maxMoneyValue)
    {
        throw new BadRequestException(
            "Order total exceeds the supported amount.");
    }

    _context.Orders.Add(order);

    await _context.SaveChangesAsync(cancellationToken);

    foreach (var item in orderItems)
    {
        item.OrderId = order.Id;
    }

    foreach (var movement in inventoryMovements)
    {
        movement.OrderId = order.Id;
    }

    _context.OrderItems.AddRange(orderItems);

    _context.InventoryMovements.AddRange(
        inventoryMovements);

    _context.OrderStatusHistories.Add(
        new OrderStatusHistory
        {
            OrderId = order.Id,
            ChangedByUserId = userId,
            PreviousStatus = null,
            NewStatus = OrderStatus.Pending,
            Comment = "Order created.",
            CreatedAt = now
        });

    _context.CartItems.RemoveRange(cartItems);

    cart.UpdatedAt = now;

    await _context.SaveChangesAsync(cancellationToken);

    var result = await BuildOrderDtoAsync(
        order.Id,
        cancellationToken);

    await transaction.CommitAsync(cancellationToken);

    return result;
}
private async Task LockCustomerAsync(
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
            "Invalid user ID.");
    }

    var users = await _context.Users
        .FromSqlInterpolated(
            $@"SELECT * FROM ""AspNetUsers""
               WHERE ""Id"" = {userId}
               FOR UPDATE")
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    var user = users.SingleOrDefault();

    if (user is null || !user.IsActive)
    {
        throw new UnauthorizedException(
            "User is unavailable.");
    }
}

private async Task<Inventory> LockInventoryAsync(
    int productId,
    CancellationToken cancellationToken)
{
    if (_context.Database.CurrentTransaction is null)
    {
        throw new InvalidOperationException(
            "An active transaction is required.");
    }

    var inventories = await _context.Inventories
        .FromSqlInterpolated(
            $@"SELECT * FROM ""Inventories""
               WHERE ""ProductId"" = {productId}
               FOR UPDATE")
        .AsTracking()
        .ToListAsync(cancellationToken);

    var inventory = inventories.SingleOrDefault();

    if (inventory is null)
    {
        throw new ConflictException(
            $"Inventory for product '{productId}' is unavailable.");
    }

    return inventory;
}

private async Task<bool> IsCategoryActiveAsync(
    int categoryId,
    CancellationToken cancellationToken)
{
    var visited = new HashSet<int>();

    int? currentCategoryId = categoryId;

    while (currentCategoryId.HasValue)
    {
        if (!visited.Add(currentCategoryId.Value))
        {
            return false;
        }

        var category = await _context.Categories
            .AsNoTracking()
            .Where(x => x.Id == currentCategoryId.Value)
            .Select(x => new
            {
                x.Id,
                x.ParentId,
                x.IsActive
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (category is null || !category.IsActive)
        {
            return false;
        }

        currentCategoryId = category.ParentId;
    }

    return true;
}

private static string GenerateOrderNumber(DateTime now)
{
    return $"DMD-{now:yyyyMMdd}-{Guid.NewGuid():N}"
        .ToUpperInvariant();
}
public async Task<PagedResult<OrderDto>> GetMyOrdersAsync(
    Guid userId,
    OrderQueryParams query,
    CancellationToken cancellationToken = default)
{
    if (userId == Guid.Empty)
    {
        throw new UnauthorizedException("Invalid user ID.");
    }

    await _queryValidator.ValidateAndThrowAsync(
        query,
        cancellationToken);

    var orders = _context.Orders
        .AsNoTracking()
        .Where(x => x.UserId == userId);

    return await GetPagedOrdersAsync(
        orders,
        query,
        cancellationToken);
}

public async Task<OrderDto> GetMyOrderByIdAsync(
    Guid userId,
    int orderId,
    CancellationToken cancellationToken = default)
{
    if (userId == Guid.Empty)
    {
        throw new UnauthorizedException("Invalid user ID.");
    }

    var exists = await _context.Orders
        .AsNoTracking()
        .AnyAsync(
            x => x.Id == orderId && x.UserId == userId,
            cancellationToken);

    if (!exists)
    {
        throw new NotFoundException("Order", orderId);
    }

    return await BuildOrderDtoAsync(
        orderId,
        cancellationToken);
}

public async Task<PagedResult<OrderDto>> GetAllAsync(
    OrderQueryParams query,
    CancellationToken cancellationToken = default)
{
    await _queryValidator.ValidateAndThrowAsync(
        query,
        cancellationToken);

    var orders = _context.Orders.AsNoTracking();

    if (query.UserId.HasValue)
    {
        orders = orders.Where(
            x => x.UserId == query.UserId.Value);
    }

    return await GetPagedOrdersAsync(
        orders,
        query,
        cancellationToken);
}

public async Task<OrderDto> GetByIdAsync(
    int orderId,
    CancellationToken cancellationToken = default)
{
    return await BuildOrderDtoAsync(
        orderId,
        cancellationToken);
}

private async Task<PagedResult<OrderDto>> GetPagedOrdersAsync(
    IQueryable<Order> orders,
    OrderQueryParams query,
    CancellationToken cancellationToken)
{
    if (!string.IsNullOrWhiteSpace(query.Search))
    {
        var search = $"%{query.Search.Trim()}%";

        orders = orders.Where(x =>
            EF.Functions.ILike(x.OrderNumber, search) ||
            EF.Functions.ILike(x.RecipientName, search) ||
            EF.Functions.ILike(x.RecipientPhone, search) ||
            _context.Users.Any(u =>
                u.Id == x.UserId &&
                ((u.Email != null && EF.Functions.ILike(u.Email, search)) ||
                 EF.Functions.ILike(u.FirstName, search) ||
                 EF.Functions.ILike(u.LastName, search) ||
                 EF.Functions.ILike(u.FirstName + " " + u.LastName, search))));
    }

    if (!string.IsNullOrWhiteSpace(query.Status))
    {
        var status = Enum.Parse<OrderStatus>(
            query.Status.Trim(),
            ignoreCase: true);

        orders = orders.Where(x => x.Status == status);
    }

    if (query.DeliveryMethodId.HasValue)
    {
        orders = orders.Where(
            x => x.DeliveryMethodId ==
                 query.DeliveryMethodId.Value);
    }

    if (query.FromDate.HasValue)
    {
        var fromDate = NormalizeOrderDate(
            query.FromDate.Value);

        orders = orders.Where(
            x => x.CreatedAt >= fromDate);
    }

    if (query.ToDate.HasValue)
    {
        var toDate = NormalizeOrderDate(
            query.ToDate.Value);

        orders = orders.Where(
            x => x.CreatedAt <= toDate);
    }

    if (query.MinTotalAmount.HasValue)
    {
        orders = orders.Where(
            x => x.TotalAmount >=
                 query.MinTotalAmount.Value);
    }

    if (query.MaxTotalAmount.HasValue)
    {
        orders = orders.Where(
            x => x.TotalAmount <=
                 query.MaxTotalAmount.Value);
    }

    orders = query.SortBy.Trim().ToLowerInvariant() switch
    {
        "oldest" => orders
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id),

        "total_asc" => orders
            .OrderBy(x => x.TotalAmount)
            .ThenBy(x => x.Id),

        "total_desc" => orders
            .OrderByDescending(x => x.TotalAmount)
            .ThenByDescending(x => x.Id),

        _ => orders
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
    };

    var totalCount = await orders.CountAsync(
        cancellationToken);

    var offset =
        ((long)query.PageNumber - 1) * query.PageSize;

    if (offset >= totalCount)
    {
        return new PagedResult<OrderDto>
        {
            Items = Array.Empty<OrderDto>(),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    var orderIds = await orders
        .Skip((int)offset)
        .Take(query.PageSize)
        .Select(x => x.Id)
        .ToListAsync(cancellationToken);

    var items = new List<OrderDto>();

    foreach (var orderId in orderIds)
    {
        items.Add(await BuildOrderDtoAsync(
            orderId,
            cancellationToken));
    }

    return new PagedResult<OrderDto>
    {
        Items = items,
        PageNumber = query.PageNumber,
        PageSize = query.PageSize,
        TotalCount = totalCount
    };
}

private static DateTime NormalizeOrderDate(DateTime date)
{
    return date.Kind switch
    {
        DateTimeKind.Utc => date,

        DateTimeKind.Local => date.ToUniversalTime(),

        _ => DateTime.SpecifyKind(
            date,
            DateTimeKind.Utc)
    };
}
private async Task<OrderDto> BuildOrderDtoAsync(
    int orderId,
    CancellationToken cancellationToken)
{
    var order = await (
        from o in _context.Orders.AsNoTracking()

        join u in _context.Users.AsNoTracking()
            on o.UserId equals u.Id

        join d in _context.DeliveryMethods.AsNoTracking()
            on o.DeliveryMethodId equals d.Id

        where o.Id == orderId

        select new OrderDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            UserId = o.UserId,

            CustomerName = u.FirstName + " " + u.LastName,
            CustomerEmail = u.Email ?? string.Empty,

            DeliveryMethodId = o.DeliveryMethodId,
            DeliveryMethodName = d.Name,

            Status = o.Status.ToString(),

            RecipientName = o.RecipientName,
            RecipientPhone = o.RecipientPhone,
            ShippingCity = o.ShippingCity,
            ShippingAddress = o.ShippingAddress,

            Subtotal = o.Subtotal,
            DiscountAmount = o.DiscountAmount,
            DeliveryFee = o.DeliveryFee,
            TaxAmount = o.TaxAmount,
            TotalAmount = o.TotalAmount,

            CustomerNote = o.CustomerNote,
            CreatedAt = o.CreatedAt,
            UpdatedAt = o.UpdatedAt
        })
        .SingleOrDefaultAsync(cancellationToken);

    if (order is null)
    {
        throw new NotFoundException("Order", orderId);
    }

    order.Items = await _context.OrderItems
        .AsNoTracking()
        .Where(x => x.OrderId == orderId)
        .OrderBy(x => x.Id)
        .Select(x => new OrderItemDto
        {
            Id = x.Id,
            ProductId = x.ProductId,
            ProductName = x.ProductName,
            ProductSku = x.ProductSku,
            UnitPrice = x.UnitPrice,
            Quantity = x.Quantity,
            DiscountAmount = x.DiscountAmount,
            TotalPrice = x.TotalPrice
        })
        .ToListAsync(cancellationToken);

    order.StatusHistory = await (
        from h in _context.OrderStatusHistories.AsNoTracking()

        join u in _context.Users.AsNoTracking()
            on h.ChangedByUserId equals (Guid?)u.Id
            into historyUsers

        from u in historyUsers.DefaultIfEmpty()

        where h.OrderId == orderId

        orderby h.CreatedAt, h.Id

        select new OrderStatusHistoryDto
        {
            Id = h.Id,
            OrderId = h.OrderId,

            ChangedByUserId = h.ChangedByUserId,

            ChangedByUserName = u == null
                ? null
                : u.FirstName + " " + u.LastName,

            PreviousStatus = h.PreviousStatus.HasValue
                ? h.PreviousStatus.Value.ToString()
                : null,

            NewStatus = h.NewStatus.ToString(),
            Comment = h.Comment,
            CreatedAt = h.CreatedAt
        })
        .ToListAsync(cancellationToken);

    return order;
}
public async Task<OrderDto> UpdateStatusAsync(
    int orderId,
    Guid changedByUserId,
    UpdateOrderStatusRequest request,
    CancellationToken cancellationToken = default)
{
    await _updateStatusValidator.ValidateAndThrowAsync(
        request,
        cancellationToken);

    if (!Enum.TryParse<OrderStatus>(
        request.Status.Trim(),
        true,
        out var newStatus))
    {
        throw new BadRequestException("Invalid order status.");
    }

    return await ChangeOrderStatusAsync(
        orderId,
        changedByUserId,
        newStatus,
        request.Comment?.Trim(),
        cancellationToken);
}
public async Task<OrderDto> CancelMyOrderAsync(
    Guid userId,
    int orderId,
    CancellationToken cancellationToken = default)
{
    if (userId == Guid.Empty)
    {
        throw new UnauthorizedException("Invalid user ID.");
    }

    await using var transaction =
        await _context.Database.BeginTransactionAsync(
            cancellationToken);

    var orders = await _context.Orders
        .FromSqlInterpolated(
            $@"SELECT * FROM ""Orders""
               WHERE ""Id"" = {orderId}
               FOR UPDATE")
        .AsTracking()
        .ToListAsync(cancellationToken);

    var order = orders.SingleOrDefault();

    if (order is null || order.UserId != userId)
    {
        throw new NotFoundException("Order", orderId);
    }

    if (order.Status != OrderStatus.Pending)
    {
        throw new ConflictException(
            "Only pending orders can be cancelled by the customer.");
    }

    await CancelLinkedPaymentAsync(order, cancellationToken);

    await _orderInventoryService.RestoreOrderInventoryAsync(
        order,
        userId,
        cancellationToken);

    var previousStatus = order.Status;
    var now = DateTime.UtcNow;

    order.Status = OrderStatus.Cancelled;
    order.UpdatedAt = now;

    _context.OrderStatusHistories.Add(
        new OrderStatusHistory
        {
            OrderId = order.Id,
            ChangedByUserId = userId,
            PreviousStatus = previousStatus,
            NewStatus = OrderStatus.Cancelled,
            Comment = "Cancelled by customer.",
            CreatedAt = now
        });

    await _context.SaveChangesAsync(cancellationToken);

    var result = await BuildOrderDtoAsync(
        order.Id,
        cancellationToken);

    await transaction.CommitAsync(cancellationToken);

    return result;
}
private async Task<OrderDto> ChangeOrderStatusAsync(
    int orderId,
    Guid changedByUserId,
    OrderStatus newStatus,
    string? comment,
    CancellationToken cancellationToken)
{
    if (changedByUserId == Guid.Empty)
    {
        throw new UnauthorizedException("Invalid user ID.");
    }

    await using var transaction =
        await _context.Database.BeginTransactionAsync(
            cancellationToken);

    var orders = await _context.Orders
        .FromSqlInterpolated(
            $@"SELECT * FROM ""Orders""
               WHERE ""Id"" = {orderId}
               FOR UPDATE")
        .AsTracking()
        .ToListAsync(cancellationToken);

    var order = orders.SingleOrDefault();

    if (order is null)
    {
        throw new NotFoundException("Order", orderId);
    }

    var previousStatus = order.Status;

    if (newStatus == OrderStatus.Paid)
    {
        throw new ConflictException(
            "Confirm payment through the Payment Module.");
    }

    if (newStatus == OrderStatus.Cancelled &&
        previousStatus is OrderStatus.Paid or OrderStatus.Processing)
    {
        throw new ConflictException(
            "Cancel a paid order through the payment refund operation.");
    }

    if (!IsValidStatusTransition(previousStatus, newStatus))
    {
        throw new ConflictException(
            $"Cannot change order status from " +
            $"{previousStatus} to {newStatus}.");
    }

    if (newStatus == OrderStatus.Cancelled)
    {
        await CancelLinkedPaymentAsync(order, cancellationToken);

        await _orderInventoryService.RestoreOrderInventoryAsync(
            order,
            changedByUserId,
            cancellationToken);
    }

    var now = DateTime.UtcNow;

    order.Status = newStatus;
    order.UpdatedAt = now;

    _context.OrderStatusHistories.Add(
        new OrderStatusHistory
        {
            OrderId = order.Id,
            ChangedByUserId = changedByUserId,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Comment = comment,
            CreatedAt = now
        });

    await _context.SaveChangesAsync(cancellationToken);

    var result = await BuildOrderDtoAsync(
        order.Id,
        cancellationToken);

    await transaction.CommitAsync(cancellationToken);

    return result;
}
// Caller must hold the order row lock in the current transaction.
private async Task CancelLinkedPaymentAsync(
    Order order,
    CancellationToken cancellationToken)
{
    if (_context.Database.CurrentTransaction is null)
    {
        throw new InvalidOperationException(
            "An active transaction is required.");
    }

    var payment = await _context.Payments
        .AsTracking()
        .SingleOrDefaultAsync(
            x => x.OrderId == order.Id,
            cancellationToken);

    if (payment is null || payment.Status == PaymentStatus.Cancelled)
    {
        return;
    }

    if (payment.Status is not (PaymentStatus.Pending or PaymentStatus.Failed))
    {
        throw new ConflictException(
            "The linked payment cannot be cancelled. Check its status.");
    }

    payment.Status = PaymentStatus.Cancelled;
    payment.UpdatedAt = DateTime.UtcNow;
}

private static bool IsValidStatusTransition(
    OrderStatus currentStatus,
    OrderStatus newStatus)
{
    return currentStatus switch
    {
        OrderStatus.Pending =>
            newStatus == OrderStatus.Cancelled,

        OrderStatus.Paid =>
            newStatus == OrderStatus.Processing,

        OrderStatus.Processing =>
            newStatus == OrderStatus.Shipped,

        OrderStatus.Shipped =>
            newStatus == OrderStatus.Delivered,

        OrderStatus.Delivered => false,

        OrderStatus.Cancelled => false,

        _ => false
    };
}
}
