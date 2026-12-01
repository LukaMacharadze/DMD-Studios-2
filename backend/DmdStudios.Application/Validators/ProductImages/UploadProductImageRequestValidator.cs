
using DmdStudios.Application.DTOs.ProductImages;
using FluentValidation;

namespace DmdStudios.Application.Validators.ProductImages;

public class UploadProductImageRequestValidator
    : AbstractValidator<UploadProductImageRequest>
{
    public UploadProductImageRequestValidator()
    {
        RuleFor(x => x.AltText)
            .MaximumLength(250);

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
