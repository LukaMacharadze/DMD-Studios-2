using DmdStudios.Application.DTOs.Carts;
using FluentValidation;

namespace DmdStudios.Application.Validators.Carts;

public class UpdateCartItemRequestValidator
    : AbstractValidator<UpdateCartItemRequest>
{
    public UpdateCartItemRequestValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");
    }
}