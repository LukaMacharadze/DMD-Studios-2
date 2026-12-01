using DmdStudios.Application.DTOs.Users;
using DmdStudios.Application.Validators.Users;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class ChangePasswordRequestValidatorTests
{
    private readonly ChangePasswordRequestValidator _validator = new();

    private static ChangePasswordRequest CreateValidRequest()
    {
        return new ChangePasswordRequest
        {
            CurrentPassword = "OldPassword!2026",
            NewPassword = "NewPassword!2026",
            ConfirmNewPassword = "NewPassword!2026"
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
    public void EmptyCurrentPassword_ShouldFailValidation(
        string value)
    {
        var request = CreateValidRequest();
        request.CurrentPassword = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.CurrentPassword);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Ab1!")]
    [InlineData("password!2026")]
    [InlineData("PASSWORD!2026")]
    [InlineData("Password!")]
    [InlineData("Password2026")]
    public void InvalidNewPassword_ShouldFailValidation(
        string value)
    {
        var request = CreateValidRequest();

        request.NewPassword = value;
        request.ConfirmNewPassword = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.NewPassword);
    }

    [Fact]
    public void SamePassword_ShouldFailValidation()
    {
        var request = CreateValidRequest();

        request.NewPassword = request.CurrentPassword;
        request.ConfirmNewPassword = request.CurrentPassword;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.NewPassword);
    }

    [Fact]
    public void PasswordMismatch_ShouldFailValidation()
    {
        var request = CreateValidRequest();

        request.ConfirmNewPassword = "Different!2026";

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ConfirmNewPassword);
    }

    [Fact]
    public void EmptyConfirmation_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.ConfirmNewPassword = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ConfirmNewPassword);
    }

    [Fact]
    public void CurrentPasswordTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.CurrentPassword = new string('A', 129);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.CurrentPassword);
    }

    [Fact]
    public void NewPasswordTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();

        request.NewPassword = "Aa1!" + new string('A', 125);
        request.ConfirmNewPassword = request.NewPassword;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.NewPassword);
    }
}