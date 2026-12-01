using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Payments;
using DmdStudios.Application.Interfaces;
using DmdStudios.Core.Entities;
using DmdStudios.Core.Enums;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly ApplicationDbContext _context;
    private readonly OrderInventoryService _inventory;
    private readonly IValidator<CreatePaymentRequest> _createValidator;
    private readonly IValidator<UpdatePaymentStatusRequest> _statusValidator;
    private readonly IValidator<PaymentQueryParams> _queryValidator;

    public PaymentService(ApplicationDbContext context,
        OrderInventoryService inventory,
        IValidator<CreatePaymentRequest> createValidator,
        IValidator<UpdatePaymentStatusRequest> statusValidator,
        IValidator<PaymentQueryParams> queryValidator)
    {
        _context = context;
        _inventory = inventory;
        _createValidator = createValidator;
        _statusValidator = statusValidator;
        _queryValidator = queryValidator;
    }

    public async Task<PaymentDto> CreateAsync(Guid userId,
        CreatePaymentRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureActiveUserAsync(userId, cancellationToken);
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var order = await LockOrderAsync(request.OrderId, cancellationToken);
        if (order.UserId != userId)
            throw new NotFoundException("Order", request.OrderId);
        if (order.Status != OrderStatus.Pending)
            throw new ConflictException("Only pending orders can receive a payment.");
        if (await _context.Payments.AnyAsync(x => x.OrderId == order.Id, cancellationToken))
            throw new ConflictException("A payment already exists for this order.");

        var payment = new Payment
        {
            OrderId = order.Id,
            PaymentMethod = Enum.Parse<PaymentMethod>(request.PaymentMethod, true),
            Status = PaymentStatus.Pending,
            Amount = order.TotalAmount,
            Currency = "GEL",
            CreatedAt = DateTime.UtcNow
        };
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync(cancellationToken);
        var result = Map(payment, order.OrderNumber);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    public async Task<PaymentDto> GetMyPaymentByOrderIdAsync(Guid userId,
        int orderId, CancellationToken cancellationToken = default)
    {
        await EnsureActiveUserAsync(userId, cancellationToken);
        var row = await Rows().SingleOrDefaultAsync(x =>
            x.Order.UserId == userId && x.Payment.OrderId == orderId, cancellationToken);
        return row is null ? throw new NotFoundException("Payment for order", orderId)
            : Map(row.Payment, row.Order.OrderNumber);
    }

    public async Task<PagedResult<PaymentDto>> GetMyPaymentsAsync(Guid userId,
        PaymentQueryParams query, CancellationToken cancellationToken = default)
    {
        await EnsureActiveUserAsync(userId, cancellationToken);
        return await GetPagedAsync(Rows().Where(x => x.Order.UserId == userId), query, cancellationToken);
    }

    public Task<PagedResult<PaymentDto>> GetAllAsync(PaymentQueryParams query,
        CancellationToken cancellationToken = default)
        => GetPagedAsync(Rows(), query, cancellationToken);

    public async Task<PaymentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var row = await Rows().SingleOrDefaultAsync(x => x.Payment.Id == id, cancellationToken);
        return row is null ? throw new NotFoundException("Payment", id)
            : Map(row.Payment, row.Order.OrderNumber);
    }

    public async Task<PaymentDto> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        var row = await Rows().SingleOrDefaultAsync(x => x.Payment.OrderId == orderId, cancellationToken);
        return row is null ? throw new NotFoundException("Payment for order", orderId)
            : Map(row.Payment, row.Order.OrderNumber);
    }

    public async Task<PaymentDto> UpdateStatusAsync(int id, Guid changedByUserId,
        UpdatePaymentStatusRequest request, CancellationToken cancellationToken = default)
    {
        await _statusValidator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureActiveUserAsync(changedByUserId, cancellationToken);
        var next = Enum.Parse<PaymentStatus>(request.Status, true);
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var orderId = await _context.Payments.AsNoTracking().Where(x => x.Id == id)
            .Select(x => (int?)x.OrderId).SingleOrDefaultAsync(cancellationToken);
        if (!orderId.HasValue) throw new NotFoundException("Payment", id);
        // Always lock the order before reading or modifying its payment.
        var order = await LockOrderAsync(orderId.Value, cancellationToken);
        var payment = await _context.Payments.AsTracking().SingleAsync(x => x.Id == id, cancellationToken);
        if (!IsValidTransition(payment.Status, next))
            throw new ConflictException($"Cannot change payment status from {payment.Status} to {next}.");
        var now = DateTime.UtcNow;
        var reference = string.IsNullOrWhiteSpace(request.TransactionId) ? null : request.TransactionId.Trim();
        if (next != PaymentStatus.Completed && reference is not null)
            throw new BadRequestException("Transaction ID can only be supplied when confirming payment.");

        if (next == PaymentStatus.Refunded)
        {
            if (order.Status != OrderStatus.Paid && order.Status != OrderStatus.Processing)
                throw new ConflictException("Refund is allowed only before shipment.");
            await _inventory.RestoreOrderInventoryAsync(order, changedByUserId, cancellationToken);
            ChangeOrderStatus(order, OrderStatus.Cancelled, changedByUserId, "Payment refund recorded.", now);
        }
        else
        {
            if (order.Status != OrderStatus.Pending)
                throw new ConflictException("The order must be pending.");
            if (next == PaymentStatus.Completed)
            {
                if (payment.Amount != order.TotalAmount)
                    throw new ConflictException("Payment amount does not match order total.");
                payment.TransactionId = reference ?? (payment.PaymentMethod == PaymentMethod.TestOnlinePayment
                    ? $"TEST-{Guid.NewGuid():N}" : null);
                payment.PaidAt = now;
                ChangeOrderStatus(order, OrderStatus.Paid, changedByUserId, "Payment confirmed.", now);
            }
            else if (next == PaymentStatus.Cancelled)
            {
                await _inventory.RestoreOrderInventoryAsync(order, changedByUserId, cancellationToken);
                ChangeOrderStatus(order, OrderStatus.Cancelled, changedByUserId, "Payment cancelled.", now);
            }
        }
        payment.Status = next;
        payment.UpdatedAt = now;
        await _context.SaveChangesAsync(cancellationToken);
        var result = Map(payment, order.OrderNumber);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private static bool IsValidTransition(PaymentStatus current, PaymentStatus next) => current switch
    {
        PaymentStatus.Pending => next is PaymentStatus.Completed or PaymentStatus.Failed or PaymentStatus.Cancelled,
        PaymentStatus.Failed => next is PaymentStatus.Pending or PaymentStatus.Cancelled,
        PaymentStatus.Completed => next == PaymentStatus.Refunded,
        _ => false
    };

    private void ChangeOrderStatus(Order order, OrderStatus next, Guid userId, string comment, DateTime now)
    {
        _context.OrderStatusHistories.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            ChangedByUserId = userId,
            PreviousStatus = order.Status,
            NewStatus = next,
            Comment = comment,
            CreatedAt = now
        });
        order.Status = next;
        order.UpdatedAt = now;
    }

    private async Task<Order> LockOrderAsync(int id, CancellationToken ct)
    {
        if (_context.Database.CurrentTransaction is null)
            throw new InvalidOperationException("An active transaction is required.");
        var orders = await _context.Orders.FromSqlInterpolated(
            $@"SELECT * FROM ""Orders"" WHERE ""Id"" = {id} FOR UPDATE")
            .AsTracking().ToListAsync(ct);
        return orders.SingleOrDefault() ?? throw new NotFoundException("Order", id);
    }

    private async Task EnsureActiveUserAsync(Guid id, CancellationToken ct)
    {
        if (id == Guid.Empty || !await _context.Users.AsNoTracking().AnyAsync(x => x.Id == id && x.IsActive, ct))
            throw new UnauthorizedException("User is unavailable.");
    }

    private sealed class PaymentRow
    {
        public Payment Payment { get; init; } = null!;
        public Order Order { get; init; } = null!;
        public string Email { get; init; } = string.Empty;
    }

    private IQueryable<PaymentRow> Rows() =>
        from p in _context.Payments.AsNoTracking()
        join o in _context.Orders.AsNoTracking() on p.OrderId equals o.Id
        join u in _context.Users.AsNoTracking() on o.UserId equals u.Id
        select new PaymentRow { Payment = p, Order = o, Email = u.Email ?? string.Empty };

    private async Task<PagedResult<PaymentDto>> GetPagedAsync(IQueryable<PaymentRow> rows,
        PaymentQueryParams query, CancellationToken ct)
    {
        await _queryValidator.ValidateAndThrowAsync(query, ct);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = $"%{query.Search.Trim()}%";
            rows = rows.Where(x => EF.Functions.ILike(x.Order.OrderNumber, search)
                || EF.Functions.ILike(x.Email, search)
                || (x.Payment.TransactionId != null && EF.Functions.ILike(x.Payment.TransactionId, search)));
        }
        if (query.OrderId.HasValue) rows = rows.Where(x => x.Payment.OrderId == query.OrderId.Value);
        if (query.UserId.HasValue) rows = rows.Where(x => x.Order.UserId == query.UserId.Value);
        if (query.PaymentMethod is not null)
        {
            var method = Enum.Parse<PaymentMethod>(query.PaymentMethod, true);
            rows = rows.Where(x => x.Payment.PaymentMethod == method);
        }
        if (query.Status is not null)
        {
            var status = Enum.Parse<PaymentStatus>(query.Status, true);
            rows = rows.Where(x => x.Payment.Status == status);
        }
        if (query.MinAmount.HasValue) rows = rows.Where(x => x.Payment.Amount >= query.MinAmount.Value);
        if (query.MaxAmount.HasValue) rows = rows.Where(x => x.Payment.Amount <= query.MaxAmount.Value);
        if (query.FromDate.HasValue)
        {
            var date = NormalizeDate(query.FromDate.Value);
            rows = rows.Where(x => x.Payment.CreatedAt >= date);
        }
        if (query.ToDate.HasValue)
        {
            var date = NormalizeDate(query.ToDate.Value);
            rows = rows.Where(x => x.Payment.CreatedAt <= date);
        }
        rows = query.SortBy.ToLowerInvariant() switch
        {
            "oldest" => rows.OrderBy(x => x.Payment.CreatedAt).ThenBy(x => x.Payment.Id),
            "amount_asc" => rows.OrderBy(x => x.Payment.Amount).ThenBy(x => x.Payment.Id),
            "amount_desc" => rows.OrderByDescending(x => x.Payment.Amount).ThenByDescending(x => x.Payment.Id),
            _ => rows.OrderByDescending(x => x.Payment.CreatedAt).ThenByDescending(x => x.Payment.Id)
        };
        var count = await rows.CountAsync(ct);
        var offset = ((long)query.PageNumber - 1) * query.PageSize;
        var items = new List<PaymentDto>();
        if (offset < count)
        {
            var page = await rows.Skip((int)offset).Take(query.PageSize).ToListAsync(ct);
            items = page.Select(x => Map(x.Payment, x.Order.OrderNumber)).ToList();
        }
        return new PagedResult<PaymentDto>
        {
            Items = items, PageNumber = query.PageNumber, PageSize = query.PageSize, TotalCount = count
        };
    }

    private static DateTime NormalizeDate(DateTime date) => date.Kind switch
    {
        DateTimeKind.Utc => date,
        DateTimeKind.Local => date.ToUniversalTime(),
        _ => DateTime.SpecifyKind(date, DateTimeKind.Utc)
    };

    private static PaymentDto Map(Payment payment, string orderNumber) => new()
    {
        Id = payment.Id,
        OrderId = payment.OrderId,
        OrderNumber = orderNumber,
        PaymentMethod = payment.PaymentMethod.ToString(),
        Status = payment.Status.ToString(),
        Amount = payment.Amount,
        Currency = payment.Currency,
        TransactionId = payment.TransactionId,
        CreatedAt = payment.CreatedAt,
        PaidAt = payment.PaidAt,
        UpdatedAt = payment.UpdatedAt
    };
}
