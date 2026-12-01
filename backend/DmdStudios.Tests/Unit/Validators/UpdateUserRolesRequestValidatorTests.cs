using DmdStudios.Application.DTOs.Users;
using DmdStudios.Application.Validators.Users;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class UpdateUserRolesRequestValidatorTests
{
    private readonly UpdateUserRolesRequestValidator _validator = new();

    [Theory]
    [InlineData("Admin")]
    [InlineData("Manager")]
    [InlineData("Customer")]
    [InlineData("admin")]
    [InlineData("MANAGER")]
    [InlineData("customer")]
    public void ValidRole_ShouldPassValidation(string role)
    {
        var request = new UpdateUserRolesRequest
        {
            Roles = new List<string> { role }
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void MultipleValidRoles_ShouldPassValidation()
    {
        var request = new UpdateUserRolesRequest
        {
            Roles = new List<string>
            {
                "Admin",
                "Manager",
                "Customer"
            }
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EmptyRoles_ShouldFailValidation()
    {
        var request = new UpdateUserRolesRequest
        {
            Roles = new List<string>()
        };

        var result = _validator.TestValidate(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void NullRoles_ShouldFailValidation()
    {
        var request = new UpdateUserRolesRequest
        {
            Roles = null!
        };

        var result = _validator.TestValidate(request);

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("SuperAdmin")]
    [InlineData("Guest")]
    [InlineData("Unknown")]
    public void InvalidRole_ShouldFailValidation(string role)
    {
        var request = new UpdateUserRolesRequest
        {
            Roles = new List<string> { role }
        };

        var result = _validator.TestValidate(request);

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("Admin", "Admin")]
    [InlineData("Admin", "admin")]
    [InlineData("Customer", "CUSTOMER")]
    public void DuplicateRoles_ShouldFailValidation(
        string firstRole,
        string secondRole)
    {
        var request = new UpdateUserRolesRequest
        {
            Roles = new List<string>
            {
                firstRole,
                secondRole
            }
        };

        var result = _validator.TestValidate(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void TooManyRoles_ShouldFailValidation()
    {
        var request = new UpdateUserRolesRequest
        {
            Roles = new List<string>
            {
                "Admin",
                "Manager",
                "Customer",
                "Admin"
            }
        };

        var result = _validator.TestValidate(request);

        Assert.False(result.IsValid);
    }
}