
using DmdStudios.Application.DTOs.ProductImages;
using FluentValidation;

namespace DmdStudios.Application.Validators.ProductImages;

public class UpdateProductImageRequestValidator
    : AbstractValidator<UpdateProductImageRequest>
{
    public UpdateProductImageRequestValidator()
    {
        RuleFor(x => x.AltText)
            .MaximumLength(250);

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
