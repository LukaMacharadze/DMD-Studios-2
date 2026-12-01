using DmdStudios.Application.Common.Exceptions;
using DmdStudios.Application.Common.Models;
using DmdStudios.Application.DTOs.Inventories;
using DmdStudios.Application.Interfaces;
using DmdStudios.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using DmdStudios.Core.Entities;

namespace DmdStudios.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly ApplicationDbContext _context;

    private readonly IValidator<StockInRequest> _stockInValidator;

    private readonly IValidator<StockOutRequest> _stockOutValidator;

    private readonly IValidator<StockAdjustmentRequest> _adjustmentValidator;

    private readonly IValidator<UpdateMinimumStockRequest> _minimumStockValidator;

    private readonly IValidator<InventoryQueryParams> _queryValidator;

    private readonly IValidator<InventoryMovementQueryParams> _movementQueryValidator;

    public InventoryService(
        ApplicationDbContext context,
        IValidator<StockInRequest> stockInValidator,
        IValidator<StockOutRequest> stockOutValidator,
        IValidator<StockAdjustmentRequest> adjustmentValidator,
        IValidator<UpdateMinimumStockRequest> minimumStockValidator,
        IValidator<InventoryQueryParams> queryValidator,
        IValidator<InventoryMovementQueryParams> movementQueryValidator)
    {
        _context = context;
        _stockInValidator = stockInValidator;
        _stockOutValidator = stockOutValidator;
        _adjustmentValidator = adjustmentValidator;
        _minimumStockValidator = minimumStockValidator;
        _queryValidator = queryValidator;
        _movementQueryValidator = movementQueryValidator;
    }
    private IQueryable<InventoryDto> GetInventoryQuery()
    {
        return
            from inventory in _context.Inventories.AsNoTracking()
            join product in _context.Products.AsNoTracking()
                on inventory.ProductId equals product.Id
            select new InventoryDto
            {
                Id = inventory.Id,
                ProductId = inventory.ProductId,
                ProductName = product.Name,
                ProductSku = product.SKU,
                Quantity = inventory.Quantity,
                MinimumStock = inventory.MinimumStock,
                UpdatedAt = inventory.UpdatedAt
            };
    }
    public async Task<PagedResult<InventoryDto>> GetAllAsync(
        InventoryQueryParams query,
        CancellationToken cancellationToken = default)
    {
        await _queryValidator.ValidateAndThrowAsync(
            query, cancellationToken);

        var inventories = GetInventoryQuery();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            inventories = inventories.Where(x =>
                EF.Functions.ILike(x.ProductName, $"%{search}%") ||
                EF.Functions.ILike(x.ProductSku, $"%{search}%"));
        }

        if (query.IsLowStock.HasValue)
        {
            inventories = inventories.Where(x =>
                (x.Quantity <= x.MinimumStock) == query.IsLowStock.Value);
        }

        if (query.IsOutOfStock.HasValue)
        {
            inventories = inventories.Where(x =>
                (x.Quantity == 0) == query.IsOutOfStock.Value);
        }

        inventories = query.SortBy switch
        {
            "name_desc" => inventories
                .OrderByDescending(x => x.ProductName)
                .ThenBy(x => x.Id),

            "quantity_asc" => inventories
                .OrderBy(x => x.Quantity)
                .ThenBy(x => x.Id),

            "quantity_desc" => inventories
                .OrderByDescending(x => x.Quantity)
                .ThenBy(x => x.Id),

            "newest" => inventories
                .OrderByDescending(x => x.UpdatedAt)
                .ThenByDescending(x => x.Id),

            "oldest" => inventories
                .OrderBy(x => x.UpdatedAt)
                .ThenBy(x => x.Id),

            _ => inventories
                .OrderBy(x => x.ProductName)
                .ThenBy(x => x.Id)
        };

        var totalCount = await inventories.CountAsync(
            cancellationToken);

        var offset = (long)(query.PageNumber - 1) * query.PageSize;

        var items = offset >= totalCount
            ? new List<InventoryDto>()
            : await inventories
                .Skip((int)offset)
                .Take(query.PageSize)
                .ToListAsync(cancellationToken);

        return new PagedResult<InventoryDto>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }
    public async Task<InventoryDto> GetByProductIdAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        var inventory = await GetInventoryQuery()
            .FirstOrDefaultAsync(
                x => x.ProductId == productId,
                cancellationToken);

        if (inventory == null)
        {
            throw new NotFoundException(
                "Inventory for product", productId);
        }

        return inventory;
    }
    public async Task<InventoryDto> StockInAsync(
        int productId,
        StockInRequest request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _stockInValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var inventory = await GetInventoryForUpdateAsync(
            productId, cancellationToken);

        if (request.Quantity > int.MaxValue - inventory.Quantity)
        {
            throw new BadRequestException(
                "Stock quantity exceeds the maximum allowed value.");
        }

        var previousQuantity = inventory.Quantity;
        var now = DateTime.UtcNow;

        inventory.Quantity += request.Quantity;
        inventory.UpdatedAt = now;

        _context.InventoryMovements.Add(new()
        {
            InventoryId = inventory.Id,
            UserId = userId,
            OrderId = null,
            MovementType = DmdStudios.Core.Enums.InventoryMovementType.StockIn,
            Quantity = request.Quantity,
            PreviousQuantity = previousQuantity,
            NewQuantity = inventory.Quantity,
            Reason = request.Reason?.Trim(),
            CreatedAt = now
        });

        await _context.SaveChangesAsync(cancellationToken);

        var result = await GetByProductIdAsync(
            productId, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }
    public async Task<InventoryDto> StockOutAsync(
        int productId,
        StockOutRequest request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _stockOutValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var inventory = await GetInventoryForUpdateAsync(
            productId, cancellationToken);

        if (request.Quantity > inventory.Quantity)
        {
            throw new ConflictException(
                "Insufficient stock quantity.");
        }

        var previousQuantity = inventory.Quantity;
        var now = DateTime.UtcNow;

        inventory.Quantity -= request.Quantity;
        inventory.UpdatedAt = now;

        _context.InventoryMovements.Add(new()
        {
            InventoryId = inventory.Id,
            UserId = userId,
            OrderId = null,
            MovementType = DmdStudios.Core.Enums.InventoryMovementType.StockOut,
            Quantity = request.Quantity,
            PreviousQuantity = previousQuantity,
            NewQuantity = inventory.Quantity,
            Reason = request.Reason?.Trim(),
            CreatedAt = now
        });

        await _context.SaveChangesAsync(cancellationToken);

        var result = await GetByProductIdAsync(
            productId, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }
    public async Task<InventoryDto> AdjustStockAsync(
        int productId,
        StockAdjustmentRequest request,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await _adjustmentValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var inventory = await GetInventoryForUpdateAsync(
            productId, cancellationToken);

        var newQuantity = request.NewQuantity!.Value;
        var previousQuantity = inventory.Quantity;

        if (newQuantity == previousQuantity)
        {
            throw new BadRequestException(
                "New quantity must differ from the current quantity.");
        }

        var difference = Math.Abs(newQuantity - previousQuantity);
        var now = DateTime.UtcNow;

        inventory.Quantity = newQuantity;
        inventory.UpdatedAt = now;

        _context.InventoryMovements.Add(new()
        {
            InventoryId = inventory.Id,
            UserId = userId,
            OrderId = null,
            MovementType = DmdStudios.Core.Enums.InventoryMovementType.Adjustment,
            Quantity = difference,
            PreviousQuantity = previousQuantity,
            NewQuantity = newQuantity,
            Reason = request.Reason.Trim(),
            CreatedAt = now
        });

        await _context.SaveChangesAsync(cancellationToken);

        var result = await GetByProductIdAsync(
            productId, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }
    public async Task<InventoryDto> UpdateMinimumStockAsync(
        int productId,
        UpdateMinimumStockRequest request,
        CancellationToken cancellationToken = default)
    {
        await _minimumStockValidator.ValidateAndThrowAsync(
            request, cancellationToken);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var inventory = await GetInventoryForUpdateAsync(
            productId, cancellationToken);

        var minimumStock = request.MinimumStock!.Value;

        if (inventory.MinimumStock != minimumStock)
        {
            inventory.MinimumStock = minimumStock;
            inventory.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }

        var result = await GetByProductIdAsync(
            productId, cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }
    public async Task<PagedResult<InventoryMovementDto>> GetMovementsAsync(
        InventoryMovementQueryParams query,
        CancellationToken cancellationToken = default)
    {
        await _movementQueryValidator.ValidateAndThrowAsync(
            query, cancellationToken);

        var movements =
            from movement in _context.InventoryMovements.AsNoTracking()
            join inventory in _context.Inventories.AsNoTracking()
                on movement.InventoryId equals inventory.Id
            join product in _context.Products.AsNoTracking()
                on inventory.ProductId equals product.Id
            join user in _context.Users.AsNoTracking()
                on movement.UserId equals (Guid?)user.Id into users
            from user in users.DefaultIfEmpty()
            select new
            {
                Movement = movement,
                ProductId = product.Id,
                ProductName = product.Name,
                UserName = user == null
                    ? null
                    : user.FirstName + " " + user.LastName
            };

        if (query.ProductId.HasValue)
        {
            movements = movements.Where(x =>
                x.ProductId == query.ProductId.Value);
        }

        if (query.UserId.HasValue)
        {
            movements = movements.Where(x =>
                x.Movement.UserId == query.UserId.Value);
        }

        if (query.OrderId.HasValue)
        {
            movements = movements.Where(x =>
                x.Movement.OrderId == query.OrderId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.MovementType))
        {
            var movementType = Enum.Parse<
                DmdStudios.Core.Enums.InventoryMovementType>(
                    query.MovementType);

            movements = movements.Where(x =>
                x.Movement.MovementType == movementType);
        }

        DateTime? fromDate = query.FromDate.HasValue
            ? NormalizeUtc(query.FromDate.Value)
            : null;

        DateTime? toDate = query.ToDate.HasValue
            ? NormalizeUtc(query.ToDate.Value)
            : null;

        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value > toDate.Value)
        {
            throw new BadRequestException(
                "Invalid date range.");
        }

        if (fromDate.HasValue)
        {
            movements = movements.Where(x =>
                x.Movement.CreatedAt >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            movements = movements.Where(x =>
                x.Movement.CreatedAt <= toDate.Value);
        }

        movements = query.SortBy == "oldest"
            ? movements
                .OrderBy(x => x.Movement.CreatedAt)
                .ThenBy(x => x.Movement.Id)
            : movements
                .OrderByDescending(x => x.Movement.CreatedAt)
                .ThenByDescending(x => x.Movement.Id);

        var totalCount = await movements.CountAsync(
            cancellationToken);

        var offset = (long)(query.PageNumber - 1) * query.PageSize;

        var items = offset >= totalCount
            ? new List<InventoryMovementDto>()
            : await movements
                .Skip((int)offset)
                .Take(query.PageSize)
                .Select(x => new InventoryMovementDto
                {
                    Id = x.Movement.Id,
                    InventoryId = x.Movement.InventoryId,
                    ProductId = x.ProductId,
                    ProductName = x.ProductName,
                    UserId = x.Movement.UserId,
                    UserName = x.UserName,
                    OrderId = x.Movement.OrderId,
                    MovementType = x.Movement.MovementType.ToString(),
                    Quantity = x.Movement.Quantity,
                    PreviousQuantity = x.Movement.PreviousQuantity,
                    NewQuantity = x.Movement.NewQuantity,
                    Reason = x.Movement.Reason,
                    CreatedAt = x.Movement.CreatedAt
                })
                .ToListAsync(cancellationToken);

        return new PagedResult<InventoryMovementDto>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    private static DateTime NormalizeUtc(DateTime value)
    {
        return value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
    private async Task<Inventory> GetInventoryForUpdateAsync(
        int productId,
        CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction == null)
        {
            throw new InvalidOperationException(
                "An active transaction is required.");
        }

        var inventories = await _context.Inventories
            .FromSqlInterpolated($"""
                SELECT * FROM "Inventories"
                WHERE "ProductId" = {productId}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        var inventory = inventories.SingleOrDefault();

        if (inventory == null)
        {
            throw new NotFoundException(
                "Inventory for product", productId);
        }

        return inventory;
    }
        public async Task<ProductAvailabilityDto> GetProductAvailabilityAsync(
        int productId,
        CancellationToken cancellationToken = default)
    {
        var availability = await (
            from product in _context.Products.AsNoTracking()

            where product.Id == productId && product.IsActive

            join inventory in _context.Inventories.AsNoTracking()
                on product.Id equals inventory.ProductId
                into inventories

            from inventory in inventories.DefaultIfEmpty()

            select new
            {
                ProductId = product.Id,

                Quantity = inventory == null
                    ? 0
                    : inventory.Quantity,

                MinimumStock = inventory == null
                    ? 0
                    : inventory.MinimumStock
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (availability == null)
        {
            throw new NotFoundException(
                "Product", productId);
        }

        var quantity = availability.Quantity;

        return new ProductAvailabilityDto
        {
            ProductId = availability.ProductId,

            AvailableQuantity = quantity,

            IsInStock = quantity > 0,

            IsLowStock = quantity > 0 &&
                         quantity <= availability.MinimumStock,

            IsOutOfStock = quantity <= 0
        };
    }
}
