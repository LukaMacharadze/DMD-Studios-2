
using DmdStudios.Application.DTOs.Colors;
using FluentValidation;

namespace DmdStudios.Application.Validators.Colors;

public class UpdateColorRequestValidator
    : AbstractValidator<UpdateColorRequest>
{
    public UpdateColorRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Color name is required.")
            .MaximumLength(100)
            .WithMessage("Color name must not exceed 100 characters.");

        RuleFor(x => x.HexCode)
            .NotEmpty()
            .WithMessage("Hex code is required.")
            .Matches(@"^#[0-9A-Fa-f]{6}$")
            .WithMessage("Hex code must be a valid 6-digit hexadecimal color.");
    }
}
