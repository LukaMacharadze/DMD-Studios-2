
using DmdStudios.Application.DTOs.ProductSpecifications;
using FluentValidation;

namespace DmdStudios.Application.Validators.ProductSpecifications;

public class UpdateProductSpecificationRequestValidator
    : AbstractValidator<UpdateProductSpecificationRequest>
{
    public UpdateProductSpecificationRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Value)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Unit)
            .MaximumLength(50);

        RuleFor(x => x.SortOrder)
            .GreaterThanOrEqualTo(0);
    }
}
