
using DmdStudios.Application.DTOs.Promotions;
using FluentValidation;

namespace DmdStudios.Application.Validators.Promotions;

public class UpdatePromotionRequestValidator
    : AbstractValidator<UpdatePromotionRequest>
{
    public UpdatePromotionRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000);

        RuleFor(x => x.DiscountPercentage)
            .GreaterThan(0)
            .LessThanOrEqualTo(100)
            .PrecisionScale(5, 2, true);

        RuleFor(x => x.StartDate)
            .NotEmpty()
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("StartDate must be in UTC.");

        RuleFor(x => x.EndDate)
            .NotEmpty()
            .Must(date => date.Kind == DateTimeKind.Utc)
            .WithMessage("EndDate must be in UTC.")
            .GreaterThan(x => x.StartDate)
            .WithMessage("EndDate must be later than StartDate.");

        RuleFor(x => x.BannerUrl)
            .MaximumLength(2048);
    }
}
