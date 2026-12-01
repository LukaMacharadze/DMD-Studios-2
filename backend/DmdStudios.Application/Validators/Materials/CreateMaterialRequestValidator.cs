using DmdStudios.Application.DTOs.Materials;
using FluentValidation;

namespace DmdStudios.Application.Validators.Materials;

public class CreateMaterialRequestValidator
    : AbstractValidator<CreateMaterialRequest>
{
    public CreateMaterialRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Material name is required.")
            .MaximumLength(150)
            .WithMessage("Material name must not exceed 150 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .WithMessage("Description must not exceed 2000 characters.");
    }
}