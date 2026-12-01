using DmdStudios.Application.DTOs.Promotions;

namespace DmdStudios.Tests.Unit.Services;

public class ProductDiscountDtoTests
{
    [Fact]
    public void NoDiscount_ShouldReturnFalse()
    {
        var discount = new ProductDiscountDto
        {
            ProductId = 1,
            OriginalPrice = 1499m,
            DiscountPercentage = 0m,
            DiscountAmount = 0m,
            FinalPrice = 1499m
        };

        Assert.False(discount.HasDiscount);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(50)]
    [InlineData(100)]
    public void PositiveDiscount_ShouldReturnTrue(
        int percentage)
    {
        var discount = new ProductDiscountDto
        {
            DiscountPercentage = percentage
        };

        Assert.True(discount.HasDiscount);
    }

    [Fact]
    public void FractionalDiscount_ShouldReturnTrue()
    {
        var discount = new ProductDiscountDto
        {
            DiscountPercentage = 0.01m
        };

        Assert.True(discount.HasDiscount);
    }

    [Fact]
    public void DefaultDiscount_ShouldReturnFalse()
    {
        var discount = new ProductDiscountDto();

        Assert.False(discount.HasDiscount);
    }
}