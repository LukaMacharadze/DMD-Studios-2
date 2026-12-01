using DmdStudios.Application.DTOs.Auth;
using DmdStudios.Application.Validators.Auth;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class LoginRequestValidatorTests
{
    private readonly LoginRequestValidator _validator = new();

    private static LoginRequest CreateValidRequest()
    {
        return new LoginRequest
        {
            Email = "customer@example.com",
            Password = "ValidPass!2026"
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
    [InlineData(" ")]
    public void EmptyPassword_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.Password = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void EmailTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Email = new string('a', 257) + "@example.com";

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void PasswordTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Password = new string('A', 129);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void MaximumPasswordLength_ShouldPassValidation()
    {
        var request = CreateValidRequest();
        request.Password = new string('A', 128);

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }
}