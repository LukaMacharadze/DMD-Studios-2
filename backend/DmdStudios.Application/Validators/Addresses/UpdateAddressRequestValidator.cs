using DmdStudios.Application.DTOs.Addresses;
using FluentValidation;

namespace DmdStudios.Application.Validators.Addresses;

public class UpdateAddressRequestValidator
    : AbstractValidator<UpdateAddressRequest>
{
    public UpdateAddressRequestValidator()
    {
        RuleFor(x => x.RecipientName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(x => x.Country)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.City)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Street)
            .NotEmpty()
            .MaximumLength(250);

        RuleFor(x => x.BuildingNumber)
            .NotEmpty()
            .MaximumLength(30);

        RuleFor(x => x.Apartment)
            .MaximumLength(30);

        RuleFor(x => x.PostalCode)
            .MaximumLength(20);

        RuleFor(x => x.AdditionalInfo)
            .MaximumLength(1000);
    }
}