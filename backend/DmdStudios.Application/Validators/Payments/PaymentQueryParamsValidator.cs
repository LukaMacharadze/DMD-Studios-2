using FluentValidation;
using DmdStudios.Application.DTOs.Payments;

namespace DmdStudios.Application.Validators.Payments;

public class PaymentQueryParamsValidator
    : AbstractValidator<PaymentQueryParams>
{
    public PaymentQueryParamsValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200);

        RuleFor(x => x.OrderId)
            .GreaterThan(0)
            .When(x => x.OrderId.HasValue);

        RuleFor(x => x.UserId)
            .Must(id => id != Guid.Empty)
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.PaymentMethod)
            .Must(value => IsAllowed(
                value,
                "CashOnDelivery",
                "BankTransfer",
                "TestOnlinePayment"))
            .When(x => x.PaymentMethod is not null)
            .WithMessage("Invalid payment method.");

        RuleFor(x => x.Status)
            .Must(value => IsAllowed(
                value,
                "Pending",
                "Completed",
                "Failed",
                "Cancelled",
                "Refunded"))
            .When(x => x.Status is not null)
            .WithMessage("Invalid payment status.");

        RuleFor(x => x.MinAmount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinAmount.HasValue);

        RuleFor(x => x.MaxAmount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxAmount.HasValue);

        RuleFor(x => x.MaxAmount)
            .GreaterThanOrEqualTo(x => x.MinAmount)
            .When(x =>
                x.MinAmount.HasValue &&
                x.MaxAmount.HasValue)
            .WithMessage(
                "Maximum amount must be greater than or equal to minimum amount.");

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate)
            .When(x =>
                x.FromDate.HasValue &&
                x.ToDate.HasValue)
            .WithMessage(
                "ToDate must be greater than or equal to FromDate.");

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .Must(value => IsAllowed(
                value,
                "newest",
                "oldest",
                "amount_asc",
                "amount_desc"))
            .WithMessage("Invalid sorting option.");
    }

    private static bool IsAllowed(
        string? value,
        params string[] allowedValues)
    {
        return value is not null &&
               allowedValues.Contains(
                   value,
                   StringComparer.OrdinalIgnoreCase);
    }
}