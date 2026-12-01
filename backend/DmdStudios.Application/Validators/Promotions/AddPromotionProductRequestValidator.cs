
using DmdStudios.Application.DTOs.Promotions;
using FluentValidation;

namespace DmdStudios.Application.Validators.Promotions;

public class AddPromotionProductRequestValidator
    : AbstractValidator<AddPromotionProductRequest>
{
    public AddPromotionProductRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0);
    }
}
