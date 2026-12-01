using DmdStudios.Application.DTOs.Orders;
using FluentValidation;

namespace DmdStudios.Application.Validators.Orders;

public class CreateOrderRequestValidator
    : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.DeliveryMethodId)
            .GreaterThan(0);

        RuleFor(x => x.RecipientName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.RecipientPhone)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(30)
            .Matches(@"^\+?[0-9\s().-]+$")
            .Must(phone => phone.Count(char.IsDigit) >= 7)
            .WithMessage(
                "Recipient phone must contain at least 7 digits.");

        RuleFor(x => x.ShippingCity)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.ShippingAddress)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.CustomerNote)
            .MaximumLength(2000);
    }
}