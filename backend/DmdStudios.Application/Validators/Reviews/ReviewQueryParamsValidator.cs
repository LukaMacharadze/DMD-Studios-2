using DmdStudios.Application.DTOs.Reviews;
using FluentValidation;

namespace DmdStudios.Application.Validators.Reviews;

public class ReviewQueryParamsValidator
    : AbstractValidator<ReviewQueryParams>
{
    private static readonly string[] AllowedSortValues =
    {
        "newest",
        "oldest",
        "rating_asc",
        "rating_desc"
    };

    public ReviewQueryParamsValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200);

        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .When(x => x.ProductId.HasValue);

        RuleFor(x => x.UserId)
            .Must(id => id != Guid.Empty)
            .When(x => x.UserId.HasValue)
            .WithMessage("UserId must not be empty.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5)
            .When(x => x.Rating.HasValue);

        RuleFor(x => x.ToDate)
            .Must((query, toDate) =>
                !query.FromDate.HasValue ||
                !toDate.HasValue ||
                toDate.Value >= query.FromDate.Value)
            .WithMessage(
                "ToDate must be greater than or equal to FromDate.");

        RuleFor(x => x.SortBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(value => AllowedSortValues.Contains(
                value,
                StringComparer.OrdinalIgnoreCase))
            .WithMessage(
                "SortBy must be newest, oldest, rating_asc or rating_desc.");
    }
}