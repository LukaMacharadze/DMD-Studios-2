using DmdStudios.Application.DTOs.Inventories;
using FluentValidation;

namespace DmdStudios.Application.Validators.Inventories;

public class StockAdjustmentRequestValidator
    : AbstractValidator<StockAdjustmentRequest>
{
    public StockAdjustmentRequestValidator()
    {
        RuleFor(x => x.NewQuantity)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("New quantity is required.")
            .GreaterThanOrEqualTo(0)
            .WithMessage("New quantity cannot be negative.");

        RuleFor(x => x.Reason)
            .NotEmpty()
            .WithMessage("Adjustment reason is required.")
            .MaximumLength(1000)
            .WithMessage("Reason must not exceed 1000 characters.");
    }
}
