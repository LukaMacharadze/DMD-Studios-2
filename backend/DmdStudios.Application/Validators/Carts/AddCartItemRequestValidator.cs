using DmdStudios.Application.DTOs.Carts;
using FluentValidation;

namespace DmdStudios.Application.Validators.Carts;

public class AddCartItemRequestValidator
    : AbstractValidator<AddCartItemRequest>
{
    public AddCartItemRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Product ID must be greater than zero.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");
    }
}