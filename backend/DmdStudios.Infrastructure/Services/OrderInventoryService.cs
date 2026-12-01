using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Core.Entities;
using DmdStudios.Core.Enums;
using DmdStudios.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DmdStudios.Infrastructure.Services;

public class OrderInventoryService
{
    private readonly ApplicationDbContext _context;

    public OrderInventoryService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task RestoreOrderInventoryAsync(
        Order order,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (_context.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException(
                "An active transaction is required.");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            throw new ConflictException(
                "Order inventory has already been restored.");
        }

        var orderItems = await _context.OrderItems
            .AsNoTracking()
            .Where(x => x.OrderId == order.Id)
            .OrderBy(x => x.ProductId)
            .ToListAsync(cancellationToken);

        var now = DateTime.UtcNow;

        foreach (var item in orderItems)
        {
            var inventory = await LockInventoryAsync(
                item.ProductId,
                cancellationToken);

            if (item.Quantity <= 0 ||
                item.Quantity > int.MaxValue - inventory.Quantity)
            {
                throw new ConflictException(
                    $"Cannot restore stock for product {item.ProductId}.");
            }

            var previousQuantity = inventory.Quantity;

            inventory.Quantity += item.Quantity;
            inventory.UpdatedAt = now;

            _context.InventoryMovements.Add(
                new InventoryMovement
                {
                    InventoryId = inventory.Id,
                    UserId = userId,
                    OrderId = order.Id,

                    MovementType =
                        InventoryMovementType.StockIn,

                    Quantity = item.Quantity,
                    PreviousQuantity = previousQuantity,
                    NewQuantity = inventory.Quantity,

                    Reason =
                        $"Order {order.OrderNumber} cancelled.",

                    CreatedAt = now
                });
        }
    }

    private async Task<Inventory> LockInventoryAsync(
        int productId,
        CancellationToken cancellationToken)
    {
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
}