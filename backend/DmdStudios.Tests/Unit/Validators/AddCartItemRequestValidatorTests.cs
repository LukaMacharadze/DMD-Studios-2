using DmdStudios.Application.DTOs.Carts;
using DmdStudios.Application.Validators.Carts;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class AddCartItemRequestValidatorTests
{
    private readonly AddCartItemRequestValidator _validator = new();

    [Fact]
    public void ValidRequest_ShouldPassValidation()
    {
        var request = new AddCartItemRequest
        {
            ProductId = 1,
            Quantity = 2
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void InvalidProductId_ShouldFailValidation(int value)
    {
        var request = new AddCartItemRequest
        {
            ProductId = value,
            Quantity = 1
        };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ProductId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void InvalidQuantity_ShouldFailValidation(int value)
    {
        var request = new AddCartItemRequest
        {
            ProductId = 1,
            Quantity = value
        };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.Quantity);
    }

    [Fact]
    public void MinimumQuantity_ShouldPassValidation()
    {
        var request = new AddCartItemRequest
        {
            ProductId = 1,
            Quantity = 1
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void DefaultRequest_ShouldFailValidation()
    {
        var request = new AddCartItemRequest();

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ProductId);

        result.ShouldHaveValidationErrorFor(
            x => x.Quantity);
    }
}