using DmdStudios.Application.DTOs.Inventories;
using FluentValidation;

namespace DmdStudios.Application.Validators.Inventories;

public class InventoryMovementQueryParamsValidator
    : AbstractValidator<InventoryMovementQueryParams>
{
    private static readonly string[] AllowedMovementTypes =
    {
        "StockIn",
        "StockOut",
        "Adjustment",
        "Return"
    };

    private static readonly string[] AllowedSortValues =
    {
        "newest",
        "oldest"
    };

    public InventoryMovementQueryParamsValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .When(x => x.ProductId.HasValue)
            .WithMessage("Product ID must be greater than zero.");

        RuleFor(x => x.UserId)
            .Must(value => value != Guid.Empty)
            .When(x => x.UserId.HasValue)
            .WithMessage("Invalid user ID.");

        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .When(x => x.OrderId.HasValue)
            .WithMessage("Order ID must be greater than zero.");

        RuleFor(x => x.MovementType)
            .Must(value => AllowedMovementTypes.Contains(value))
            .When(x => x.MovementType != null)
            .WithMessage("Invalid movement type.");

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithMessage("ToDate must be greater than or equal to FromDate.");

        RuleFor(x => x.SortBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("SortBy is required.")
            .Must(value => AllowedSortValues.Contains(value))
            .WithMessage("Invalid sorting option.");
    }
}