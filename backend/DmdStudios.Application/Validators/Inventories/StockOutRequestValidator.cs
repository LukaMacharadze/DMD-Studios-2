using DmdStudios.Application.DTOs.Inventories;
using FluentValidation;

namespace DmdStudios.Application.Validators.Inventories;

public class StockOutRequestValidator : AbstractValidator<StockOutRequest>
{
    public StockOutRequestValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");

        RuleFor(x => x.Reason)
            .MaximumLength(1000)
            .WithMessage("Reason must not exceed 1000 characters.");
    }
}