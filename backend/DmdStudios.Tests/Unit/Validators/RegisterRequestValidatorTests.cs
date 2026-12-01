using DmdStudios.Application.DTOs.Auth;
using DmdStudios.Application.Validators.Auth;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator _validator = new();

    private static RegisterRequest CreateValidRequest()
    {
        return new RegisterRequest
        {
            FirstName = "Test",
            LastName = "Customer",
            Email = "customer@example.com",
            Password = "ValidPass!2026",
            ConfirmPassword = "ValidPass!2026"
        };
    }

    [Fact]
    public void ValidRequest_ShouldPassValidation()
    {
        var request = CreateValidRequest();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void InvalidFirstName_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.FirstName = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void InvalidLastName_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.LastName = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.LastName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("customer@")]
    [InlineData("@example.com")]
    public void InvalidEmail_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.Email = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Ab1!")]
    [InlineData("password!2026")]
    [InlineData("PASSWORD!2026")]
    [InlineData("Password!")]
    [InlineData("Password2026")]
    public void InvalidPassword_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.Password = value;
        request.ConfirmPassword = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void PasswordMismatch_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.ConfirmPassword = "Different!2026";

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ConfirmPassword);
    }

    [Fact]
    public void FirstNameTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.FirstName = new string('A', 101);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    [Fact]
    public void LastNameTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.LastName = new string('A', 101);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.LastName);
    }
}