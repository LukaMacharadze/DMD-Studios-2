using DmdStudios.Application.DTOs.Promotions;
using DmdStudios.Application.Validators.Promotions;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class CreatePromotionRequestValidatorTests
{
    private readonly CreatePromotionRequestValidator _validator = new();

    private static CreatePromotionRequest CreateValidRequest()
    {
        var now = DateTime.UtcNow;

        return new CreatePromotionRequest
        {
            Name = "Winter Sale",
            Description = "Furniture discount",
            DiscountPercentage = 20m,
            StartDate = now.AddDays(1),
            EndDate = now.AddDays(10),
            IsActive = true
        };
    }

    [Fact]
    public void ValidPromotion_ShouldPassValidation()
    {
        var request = CreateValidRequest();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void EmptyName_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.Name = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void NameTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Name = new string('A', 201);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData(-10)]
    [InlineData(0)]
    [InlineData(101)]
    [InlineData(150)]
    public void InvalidDiscount_ShouldFailValidation(int value)
    {
        var request = CreateValidRequest();
        request.DiscountPercentage = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.DiscountPercentage);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(20)]
    [InlineData(50)]
    [InlineData(100)]
    public void ValidDiscount_ShouldPassValidation(int value)
    {
        var request = CreateValidRequest();
        request.DiscountPercentage = value;

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EndDateBeforeStartDate_ShouldFailValidation()
    {
        var request = CreateValidRequest();

        request.EndDate = request.StartDate.AddDays(-1);

        var result = _validator.TestValidate(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void EqualDates_ShouldFailValidation()
    {
        var request = CreateValidRequest();

        request.EndDate = request.StartDate;

        var result = _validator.TestValidate(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void DescriptionTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Description = new string('A', 2001);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(
            x => x.Description);
    }

    [Fact]
    public void OptionalFields_ShouldAllowNull()
    {
        var request = CreateValidRequest();

        request.Description = null;
        request.BannerUrl = null;

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }
}