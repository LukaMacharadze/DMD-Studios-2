using DmdStudios.Application.DTOs.Orders;
using FluentValidation;

namespace DmdStudios.Application.Validators.Orders;

public class UpdateOrderStatusRequestValidator
    : AbstractValidator<UpdateOrderStatusRequest>
{
    private static readonly HashSet<string> AllowedStatuses =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Pending",
            "Paid",
            "Processing",
            "Shipped",
            "Delivered",
            "Cancelled"
        };

    public UpdateOrderStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(30)
            .Must(status => AllowedStatuses.Contains(status.Trim()))
            .WithMessage("Invalid order status.");

        RuleFor(x => x.Comment)
            .MaximumLength(2000);

        RuleFor(x => x.Comment)
            .NotEmpty()
            .When(x => string.Equals(
                x.Status?.Trim(),
                "Cancelled",
                StringComparison.OrdinalIgnoreCase))
            .WithMessage("Cancellation reason is required.");
    }
}