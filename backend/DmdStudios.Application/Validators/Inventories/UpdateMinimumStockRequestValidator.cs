using DmdStudios.Application.DTOs.Inventories;
using FluentValidation;

namespace DmdStudios.Application.Validators.Inventories;

public class UpdateMinimumStockRequestValidator
    : AbstractValidator<UpdateMinimumStockRequest>
{
    public UpdateMinimumStockRequestValidator()
    {
        RuleFor(x => x.MinimumStock)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Minimum stock is required.")
            .GreaterThanOrEqualTo(0)
            .WithMessage("Minimum stock cannot be negative.");
    }
}