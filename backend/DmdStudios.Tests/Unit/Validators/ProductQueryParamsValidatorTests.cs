using DmdStudios.Application.DTOs.Products;
using DmdStudios.Application.Validators.Products;
using FluentValidation.TestHelper;

namespace DmdStudios.Tests.Unit.Validators;

public class ProductQueryParamsValidatorTests
{
    private readonly ProductQueryParamsValidator _validator = new();

    [Fact]
    public void DefaultQuery_ShouldPassValidation()
    {
        var query = new ProductQueryParams();

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("newest")]
    [InlineData("oldest")]
    [InlineData("price_asc")]
    [InlineData("price_desc")]
    [InlineData("name_asc")]
    [InlineData("name_desc")]
    public void ValidSortBy_ShouldPassValidation(string value)
    {
        var query = new ProductQueryParams
        {
            SortBy = value
        };

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("random")]
    [InlineData("rating_desc")]
    public void InvalidSortBy_ShouldFailValidation(string value)
    {
        var query = new ProductQueryParams
        {
            SortBy = value
        };

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void SearchTooLong_ShouldFailValidation()
    {
        var query = new ProductQueryParams
        {
            Search = new string('A', 201)
        };

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.Search);
    }

    [Fact]
    public void NegativeMinPrice_ShouldFailValidation()
    {
        var query = new ProductQueryParams
        {
            MinPrice = -1m
        };

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.MinPrice);
    }

    [Fact]
    public void NegativeMaxPrice_ShouldFailValidation()
    {
        var query = new ProductQueryParams
        {
            MaxPrice = -1m
        };

        var result = _validator.TestValidate(query);

        result.ShouldHaveValidationErrorFor(x => x.MaxPrice);
    }

    [Fact]
    public void InvalidPriceRange_ShouldFailValidation()
    {
        var query = new ProductQueryParams
        {
            MinPrice = 1000m,
            MaxPrice = 500m
        };

        var result = _validator.TestValidate(query);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ValidPriceRange_ShouldPassValidation()
    {
        var query = new ProductQueryParams
        {
            MinPrice = 100m,
            MaxPrice = 1000m
        };

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EqualMinAndMaxPrice_ShouldPassValidation()
    {
        var query = new ProductQueryParams
        {
            MinPrice = 500m,
            MaxPrice = 500m
        };

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CombinedFilters_ShouldPassValidation()
    {
        var query = new ProductQueryParams
        {
            Search = "sofa",
            CategoryId = 1,
            BrandId = 1,
            MaterialId = 1,
            ColorId = 1,
            MinPrice = 100m,
            MaxPrice = 2000m,
            IsFeatured = true,
            SortBy = "price_asc",
            PageNumber = 1,
            PageSize = 12
        };

        var result = _validator.TestValidate(query);

        result.ShouldNotHaveAnyValidationErrors();
    }
}