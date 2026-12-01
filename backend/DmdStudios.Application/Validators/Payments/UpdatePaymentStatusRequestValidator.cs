using FluentValidation;
using DmdStudios.Application.DTOs.Payments;

namespace DmdStudios.Application.Validators.Payments;

public class UpdatePaymentStatusRequestValidator
    : AbstractValidator<UpdatePaymentStatusRequest>
{
    public UpdatePaymentStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Payment status is required.")
            .Must(BeValidPaymentStatus)
            .WithMessage(
                "Payment status must be Pending, Completed, " +
                "Failed, Cancelled or Refunded.");

        RuleFor(x => x.TransactionId)
            .MaximumLength(255)
            .WithMessage(
                "Transaction ID must not exceed 255 characters.");
    }

    private static bool BeValidPaymentStatus(string status)
    {
        return string.Equals(
                   status,
                   "Pending",
                   StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                   status,
                   "Completed",
                   StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                   status,
                   "Failed",
                   StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                   status,
                   "Cancelled",
                   StringComparison.OrdinalIgnoreCase)
            || string.Equals(
                   status,
                   "Refunded",
                   StringComparison.OrdinalIgnoreCase);
    }
}