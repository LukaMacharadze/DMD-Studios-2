using DmdStudios.Application.DTOs.Users;
using FluentValidation;

namespace DmdStudios.Application.Validators.Users;

public class UpdateUserRolesRequestValidator
    : AbstractValidator<UpdateUserRolesRequest>
{
    private static readonly HashSet<string> AllowedRoles =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Admin",
            "Manager",
            "Customer"
        };

    public UpdateUserRolesRequestValidator()
    {
        RuleFor(x => x.Roles)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .NotEmpty()
            .WithMessage("At least one role must be specified.")
            .Must(roles => roles.Count <= AllowedRoles.Count)
            .WithMessage("Too many roles specified.")
            .Must(roles =>
                roles.Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == roles.Count)
            .WithMessage("Duplicate roles are not allowed.");

        RuleForEach(x => x.Roles)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .Must(role => AllowedRoles.Contains(role))
            .WithMessage("Invalid role specified.");
    }
}