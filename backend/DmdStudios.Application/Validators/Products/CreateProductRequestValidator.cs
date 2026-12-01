using DmdStudios.Application.DTOs.Products;
using FluentValidation;

namespace DmdStudios.Application.Validators.Products;

public class CreateProductRequestValidator
    : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Product name is required.")
            .MaximumLength(200)
            .WithMessage("Product name must not exceed 200 characters.");

        RuleFor(x => x.Slug)
            .NotEmpty()
            .WithMessage("Slug is required.")
            .MaximumLength(250)
            .Matches(@"^[a-z0-9]+(-[a-z0-9]+)*\z")
            .WithMessage("Slug must contain lowercase letters, numbers and hyphens.");

        RuleFor(x => x.SKU)
            .NotEmpty()
            .WithMessage("SKU is required.")
            .MaximumLength(100)
            .WithMessage("SKU must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .MaximumLength(5000)
            .WithMessage("Description must not exceed 5000 characters.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Price cannot be negative.")
            .PrecisionScale(18, 2, true)
            .WithMessage("Price must have a maximum of 18 digits and 2 decimal places.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage("A valid category ID is required.");

        RuleFor(x => x.BrandId)
            .GreaterThan(0)
            .When(x => x.BrandId.HasValue);

        RuleFor(x => x.MaterialId)
            .GreaterThan(0)
            .When(x => x.MaterialId.HasValue);

        RuleFor(x => x.ColorId)
            .GreaterThan(0)
            .When(x => x.ColorId.HasValue);
    }
}