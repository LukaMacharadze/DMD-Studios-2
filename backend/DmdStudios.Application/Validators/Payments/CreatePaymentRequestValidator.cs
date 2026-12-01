using FluentValidation;
using DmdStudios.Application.DTOs.Payments;

namespace DmdStudios.Application.Validators.Payments;

public class CreatePaymentRequestValidator
    : AbstractValidator<CreatePaymentRequest>
{
    public CreatePaymentRequestValidator()
    {
        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .WithMessage("Order ID must be greater than zero.");

        RuleFor(x => x.PaymentMethod)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Payment method is required.")
            .Must(BeValidPaymentMethod)
            .WithMessage(
                "Payment method must be CashOnDelivery, " +
                "BankTransfer or TestOnlinePayment.");
    }

    private static bool BeValidPaymentMethod(string paymentMethod)
    {
        return string.Equals(
                   paymentMethod,
                   "CashOnDelivery",
                   StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                   paymentMethod,
                   "BankTransfer",
                   StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                   paymentMethod,
                   "TestOnlinePayment",
                   StringComparison.OrdinalIgnoreCase);
    }
}