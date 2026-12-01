using DmdStudios.Application.DTOs.Brands;
using FluentValidation;

namespace DmdStudios.Application.Validators.Brands;

public class CreateBrandRequestValidator
    : AbstractValidator<CreateBrandRequest>
{
    public CreateBrandRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Brand name is required.")
            .MaximumLength(150)
            .WithMessage("Brand name must not exceed 150 characters.");

        RuleFor(x => x.Slug)
            .NotEmpty()
            .WithMessage("Brand slug is required.")
            .MaximumLength(200)
            .WithMessage("Brand slug must not exceed 200 characters.")
            .Matches(@"^[a-z0-9]+(-[a-z0-9]+)*\z")
            .WithMessage("Brand slug must contain only lowercase letters, numbers and hyphens.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.LogoUrl)
            .MaximumLength(500)
            .WithMessage("Logo URL must not exceed 500 characters.");
    }
}