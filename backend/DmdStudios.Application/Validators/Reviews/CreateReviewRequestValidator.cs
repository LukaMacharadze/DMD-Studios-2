using DmdStudios.Application.DTOs.Reviews;
using FluentValidation;

namespace DmdStudios.Application.Validators.Reviews;

public class CreateReviewRequestValidator
    : AbstractValidator<CreateReviewRequest>
{
    public CreateReviewRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0);

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5);

        RuleFor(x => x.Comment)
            .MaximumLength(2000);
    }
}