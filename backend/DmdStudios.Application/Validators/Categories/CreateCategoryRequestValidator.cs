using DmdStudios.Application.DTOs.Categories;
using FluentValidation;

namespace DmdStudios.Application.Validators.Categories;

public class CreateCategoryRequestValidator
    : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Category name is required.")
            .MaximumLength(150)
            .WithMessage("Category name must not exceed 150 characters.");

        RuleFor(x => x.Slug)
            .NotEmpty()
            .WithMessage("Category slug is required.")
            .MaximumLength(200)
            .WithMessage("Category slug must not exceed 200 characters.")
            .Matches("^[a-z0-9]+(-[a-z0-9]+)*$")
            .WithMessage("Slug must contain lowercase letters, numbers and hyphens only.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(500)
            .WithMessage("Image URL must not exceed 500 characters.");

        RuleFor(x => x.ParentId)
            .GreaterThan(0)
            .When(x => x.ParentId.HasValue)
            .WithMessage("Parent category ID must be greater than zero.");
    }
}