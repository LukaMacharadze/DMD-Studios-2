using DmdStudios.Application.DTOs.DeliveryMethods;
using FluentValidation;

namespace DmdStudios.Application.Validators.DeliveryMethods;

public class UpdateDeliveryMethodRequestValidator
    : AbstractValidator<UpdateDeliveryMethodRequest>
{
    public UpdateDeliveryMethodRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Description)
            .MaximumLength(2000);

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(18, 2, true);

        RuleFor(x => x.EstimatedMinDays)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.EstimatedMaxDays)
            .GreaterThanOrEqualTo(0)
            .GreaterThanOrEqualTo(x => x.EstimatedMinDays)
            .WithMessage(
                "Maximum delivery days cannot be less than minimum delivery days.");
    }
}