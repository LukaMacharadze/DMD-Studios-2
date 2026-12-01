using DmdStudios.Application.DTOs.Products;
using DmdStudios.Application.Validators.Products;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class CreateProductRequestValidatorTests
{
    private readonly CreateProductRequestValidator _validator = new();

    private static CreateProductRequest CreateValidRequest()
    {
        return new CreateProductRequest
        {
            Name = "Modern Sofa",
            Slug = "modern-sofa",
            SKU = "DMD-TEST-001",
            Description = "Modern furniture for living rooms.",
            Price = 1499.99m,
            CategoryId = 1,
            BrandId = 1,
            MaterialId = 1,
            ColorId = 1,
            IsActive = true,
            IsFeatured = false
        };
    }

    [Fact]
    public void ValidProduct_ShouldPassValidation()
    {
        var request = CreateValidRequest();

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void InvalidName_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.Name = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Modern-Sofa")]
    [InlineData("modern sofa")]
    [InlineData("modern_sofa")]
    [InlineData("-modern-sofa")]
    [InlineData("modern-sofa-")]
    [InlineData("modern--sofa")]
    public void InvalidSlug_ShouldFailValidation(string value)
    {
        var request = CreateValidRequest();
        request.Slug = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Slug);
    }

    [Fact]
    public void EmptySku_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.SKU = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.SKU);
    }

    [Fact]
    public void EmptyDescription_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Description = string.Empty;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void NegativePrice_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Price = -1m;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void InvalidPricePrecision_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Price = 1499.999m;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void ZeroPrice_ShouldPassValidation()
    {
        var request = CreateValidRequest();
        request.Price = 0m;

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void InvalidCategoryId_ShouldFailValidation(int value)
    {
        var request = CreateValidRequest();
        request.CategoryId = value;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.CategoryId);
    }

    [Fact]
    public void OptionalReferences_ShouldAllowNull()
    {
        var request = CreateValidRequest();

        request.BrandId = null;
        request.MaterialId = null;
        request.ColorId = null;

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void InvalidOptionalReferences_ShouldFailValidation()
    {
        var request = CreateValidRequest();

        request.BrandId = 0;
        request.MaterialId = -1;
        request.ColorId = 0;

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.BrandId);
        result.ShouldHaveValidationErrorFor(x => x.MaterialId);
        result.ShouldHaveValidationErrorFor(x => x.ColorId);
    }

    [Fact]
    public void NameTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Name = new string('A', 201);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void DescriptionTooLong_ShouldFailValidation()
    {
        var request = CreateValidRequest();
        request.Description = new string('A', 5001);

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }
}