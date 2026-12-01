using DmdStudios.Application.DTOs.Orders;
using FluentValidation;

namespace DmdStudios.Application.Validators.Orders;

public class OrderQueryParamsValidator
    : AbstractValidator<OrderQueryParams>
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

    private static readonly HashSet<string> AllowedSortOptions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "newest",
            "oldest",
            "total_asc",
            "total_desc"
        };

    public OrderQueryParamsValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200);

        RuleFor(x => x.Status)
            .MaximumLength(30)
            .Must(status => AllowedStatuses.Contains(status!.Trim()))
            .When(x => !string.IsNullOrWhiteSpace(x.Status))
            .WithMessage("Invalid order status.");

        RuleFor(x => x.UserId)
            .Must(userId => userId != Guid.Empty)
            .When(x => x.UserId.HasValue)
            .WithMessage("Invalid user ID.");

        RuleFor(x => x.DeliveryMethodId)
            .GreaterThan(0)
            .When(x => x.DeliveryMethodId.HasValue);

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate)
            .When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithMessage(
                "ToDate must be greater than or equal to FromDate.");

        RuleFor(x => x.MinTotalAmount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinTotalAmount.HasValue);

        RuleFor(x => x.MaxTotalAmount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxTotalAmount.HasValue);

        RuleFor(x => x.MaxTotalAmount)
            .GreaterThanOrEqualTo(x => x.MinTotalAmount)
            .When(x => x.MinTotalAmount.HasValue &&
                       x.MaxTotalAmount.HasValue)
            .WithMessage(
                "MaxTotalAmount must be greater than or equal to MinTotalAmount.");

        RuleFor(x => x.SortBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(30)
            .Must(sortBy => AllowedSortOptions.Contains(sortBy.Trim()))
            .WithMessage("Invalid sort option.");
    }
}