using DmdStudios.Application.DTOs.Users;
using FluentValidation;

namespace DmdStudios.Application.Validators.Users;

public class UpdateUserStatusRequestValidator
    : AbstractValidator<UpdateUserStatusRequest>
{
    public UpdateUserStatusRequestValidator()
    {
        RuleFor(x => x.IsActive)
            .NotNull()
            .WithMessage("User active status must be specified.");
    }
}