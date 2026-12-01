using DmdStudios.Application.DTOs.Users;
using FluentValidation;

namespace DmdStudios.Application.Validators.Users;

public class UserQueryParamsValidator
    : AbstractValidator<UserQueryParams>
{
    private static readonly HashSet<string> AllowedRoles =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Admin",
            "Manager",
            "Customer"
        };

    private static readonly HashSet<string> AllowedSortValues =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "newest",
            "oldest",
            "name_asc",
            "name_desc",
            "email_asc",
            "email_desc"
        };

    public UserQueryParamsValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(256);

        RuleFor(x => x.Role)
            .Must(role => AllowedRoles.Contains(role!))
            .WithMessage("Invalid role filter.")
            .When(x => !string.IsNullOrWhiteSpace(x.Role));

        RuleFor(x => x.ToDate)
            .Must((query, toDate) =>
                !query.FromDate.HasValue ||
                !toDate.HasValue ||
                toDate.Value >= query.FromDate.Value)
            .WithMessage("ToDate must be greater than or equal to FromDate.");

        RuleFor(x => x.SortBy)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(sortBy => AllowedSortValues.Contains(sortBy))
            .WithMessage("Invalid sorting option.");
    }
}