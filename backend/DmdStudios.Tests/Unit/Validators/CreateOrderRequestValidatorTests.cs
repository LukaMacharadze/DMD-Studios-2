using DmdStudios.Application.DTOs.Orders;
using DmdStudios.Application.Validators.Orders;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class CreateOrderRequestValidatorTests
{
    private readonly CreateOrderRequestValidator _validator = new();

    private static CreateOrderRequest CreateValidRequest()
    {
        return new CreateOrderRequest
        {
            DeliveryMethodId = 2,
            RecipientName = "Test Customer",
            RecipientPhone = "+995555123456",
            ShippingCity = "Tbilisi",
            ShippingAddress = "Test Street 10",
            CustomerNote = "Test order"
        };
    }

    [Fact]
    public void ValidOrder_ShouldPassValidation()
    {
        var request = CreateValidRequest();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidDeliveryMethodId_ShouldFailValidation(int value)
    {
        var request = CreateValidRequest();
        request.DeliveryMethodId = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.DeliveryMethodId);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void EmptyRecipientName_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.RecipientName = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.RecipientName);
    }

    [Fact]
    public void RecipientNameTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.RecipientName = new string('A', 201);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.RecipientName);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void EmptyPhone_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.RecipientPhone = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.RecipientPhone);
    }

    [Fact]
    public void PhoneTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.RecipientPhone = new string('1', 31);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.RecipientPhone);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void EmptyShippingCity_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.ShippingCity = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ShippingCity);
    }

    [Fact]
    public void ShippingCityTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.ShippingCity = new string('A', 151);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ShippingCity);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void EmptyShippingAddress_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.ShippingAddress = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ShippingAddress);
    }

    [Fact]
    public void ShippingAddressTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.ShippingAddress = new string('A', 501);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.ShippingAddress);
    }

    [Fact]
    public void CustomerNote_ShouldAllowNull()
    {
        var request = CreateValidRequest();
        request.CustomerNote = null;

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CustomerNoteTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.CustomerNote = new string('A', 2001);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.CustomerNote);
    }
}