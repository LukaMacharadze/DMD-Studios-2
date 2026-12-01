using DmdStudios.Application.DTOs.Carts;

namespace DmdStudios.Tests.Unit.Services;

public class CartItemTests
{
    [Fact]
    public void TotalPrice_WithoutDiscount_ShouldBeCorrect()
    {
        var item = new CartItemDto
        {
            UnitPrice = 500m,
            Quantity = 3
        };

        Assert.Equal(1500m, item.TotalPrice);
        Assert.False(item.HasDiscount);
    }

    [Fact]
    public void FinalUnitPrice_WithDiscount_ShouldBeCorrect()
    {
        var item = new CartItemDto
        {
            UnitPrice = 1000m,
            DiscountPercentage = 20m,
            UnitDiscountAmount = 200m,
            Quantity = 1
        };

        Assert.Equal(800m, item.FinalUnitPrice);
        Assert.True(item.HasDiscount);
    }

    [Fact]
    public void TotalDiscountAmount_ShouldBeCorrect()
    {
        var item = new CartItemDto
        {
            UnitPrice = 1000m,
            DiscountPercentage = 20m,
            UnitDiscountAmount = 200m,
            Quantity = 3
        };

        Assert.Equal(600m, item.TotalDiscountAmount);
    }

    [Fact]
    public void TotalPrice_WithDiscount_ShouldBeCorrect()
    {
        var item = new CartItemDto
        {
            UnitPrice = 1499m,
            DiscountPercentage = 30m,
            UnitDiscountAmount = 449.70m,
            Quantity = 2
        };

        Assert.Equal(1049.30m, item.FinalUnitPrice);
        Assert.Equal(899.40m, item.TotalDiscountAmount);
        Assert.Equal(2098.60m, item.TotalPrice);
    }

    [Fact]
    public void FullDiscount_ShouldResultInZeroPrice()
    {
        var item = new CartItemDto
        {
            UnitPrice = 500m,
            DiscountPercentage = 100m,
            UnitDiscountAmount = 500m,
            Quantity = 2
        };

        Assert.Equal(0m, item.FinalUnitPrice);
        Assert.Equal(0m, item.TotalPrice);
        Assert.Equal(1000m, item.TotalDiscountAmount);
        Assert.True(item.HasDiscount);
    }

    [Theory]
    [InlineData(true, 2, 10, true)]
    [InlineData(true, 5, 5, true)]
    [InlineData(true, 6, 5, false)]
    [InlineData(true, 1, 0, false)]
    [InlineData(false, 1, 10, false)]
    [InlineData(true, 0, 10, false)]
    [InlineData(true, -1, 10, false)]
    public void IsAvailable_ShouldBeCalculatedCorrectly(
        bool isProductActive,
        int quantity,
        int availableStock,
        bool expected)
    {
        var item = new CartItemDto
        {
            IsProductActive = isProductActive,
            Quantity = quantity,
            AvailableStock = availableStock
        };

        Assert.Equal(expected, item.IsAvailable);
    }
}