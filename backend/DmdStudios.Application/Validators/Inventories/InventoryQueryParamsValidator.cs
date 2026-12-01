using DmdStudios.Application.DTOs.Inventories;
using FluentValidation;

namespace DmdStudios.Application.Validators.Inventories;

public class InventoryQueryParamsValidator
    : AbstractValidator<InventoryQueryParams>
{
    private static readonly string[] AllowedSortValues =
    {
        "name_asc",
        "name_desc",
        "quantity_asc",
        "quantity_desc",
        "newest",
        "oldest"
    };

    public InventoryQueryParamsValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(200)
            .WithMessage("Search must not exceed 200 characters.");

        RuleFor(x => x.SortBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("SortBy is required.")
            .Must(value => AllowedSortValues.Contains(value))
            .WithMessage("Invalid sorting option.");
    }
}