using DmdStudios.Application.DTOs.Reviews;
using FluentValidation;

namespace DmdStudios.Application.Validators.Reviews;

public class UpdateReviewRequestValidator
    : AbstractValidator<UpdateReviewRequest>
{
    public UpdateReviewRequestValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5);

        RuleFor(x => x.Comment)
            .MaximumLength(2000);
    }
}