
using DmdStudios.Application.DTOs.Promotions;
using FluentValidation;

namespace DmdStudios.Application.Validators.Promotions;

public class PromotionQueryParamsValidator
    : AbstractValidator<PromotionQueryParams>
{
    public PromotionQueryParamsValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200);

        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .When(x => x.ProductId.HasValue);

        RuleFor(x => x.MinDiscountPercentage)
            .InclusiveBetween(0m, 100m)
            .When(x => x.MinDiscountPercentage.HasValue);

        RuleFor(x => x.MaxDiscountPercentage)
            .InclusiveBetween(0m, 100m)
            .When(x => x.MaxDiscountPercentage.HasValue);

        RuleFor(x => x.MaxDiscountPercentage)
            .GreaterThanOrEqualTo(x => x.MinDiscountPercentage)
            .When(x => x.MinDiscountPercentage.HasValue &&
                       x.MaxDiscountPercentage.HasValue)
            .WithMessage(
                "MaxDiscountPercentage must be greater than or equal to MinDiscountPercentage.");

        RuleFor(x => x.FromDate)
            .Must(date => !date.HasValue ||
                          date.Value.Kind == DateTimeKind.Utc)
            .WithMessage("FromDate must be in UTC.");

        RuleFor(x => x.ToDate)
            .Must(date => !date.HasValue ||
                          date.Value.Kind == DateTimeKind.Utc)
            .WithMessage("ToDate must be in UTC.");

        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate)
            .When(x => x.FromDate.HasValue &&
                       x.ToDate.HasValue)
            .WithMessage(
                "ToDate must be greater than or equal to FromDate.");

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .Must(sortBy => sortBy is
                "newest" or
                "oldest" or
                "discount_asc" or
                "discount_desc" or
                "start_date_asc" or
                "start_date_desc")
            .WithMessage("Invalid sorting option.");
    }
}
