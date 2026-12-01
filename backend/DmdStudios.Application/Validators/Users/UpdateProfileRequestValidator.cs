using DmdStudios.Application.DTOs.Users;
using FluentValidation;

namespace DmdStudios.Application.Validators.Users;

public class UpdateProfileRequestValidator
    : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(30)
            .Matches(@"^\+?[0-9\s()\-]+$")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
    }
}