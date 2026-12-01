using DmdStudios.Application.DTOs.Products;
using FluentValidation;

namespace DmdStudios.Application.Validators.Products;

public class ProductQueryParamsValidator
    : AbstractValidator<ProductQueryParams>
{
    public ProductQueryParamsValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200)
            .WithMessage("Search must not exceed 200 characters.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .When(x => x.CategoryId.HasValue);

        RuleFor(x => x.BrandId)
            .GreaterThan(0)
            .When(x => x.BrandId.HasValue);

        RuleFor(x => x.MaterialId)
            .GreaterThan(0)
            .When(x => x.MaterialId.HasValue);

        RuleFor(x => x.ColorId)
            .GreaterThan(0)
            .When(x => x.ColorId.HasValue);

        RuleFor(x => x.MinPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxPrice.HasValue);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(x => x.MinPrice)
            .When(x => x.MinPrice.HasValue && x.MaxPrice.HasValue)
            .WithMessage("Maximum price cannot be less than minimum price.");

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .Must(value => value is
                "newest" or
                "oldest" or
                "price_asc" or
                "price_desc" or
                "name_asc" or
                "name_desc")
            .WithMessage("Invalid sorting option.");
    }
}