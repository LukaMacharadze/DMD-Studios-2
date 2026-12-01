using DmdStudios.Application.DTOs.Carts;

namespace DmdStudios.Tests.Unit.Services;

public class CartDtoTests
{
    private static CartDto CreateCart()
    {
        return new CartDto
        {
            Items = new List<CartItemDto>
            {
                new CartItemDto
                {
                    ProductId = 1,
                    UnitPrice = 1000m,
                    Quantity = 2,
                    DiscountPercentage = 20m,
                    UnitDiscountAmount = 200m,
                    AvailableStock = 10,
                    IsProductActive = true
                },
                new CartItemDto
                {
                    ProductId = 2,
                    UnitPrice = 500m,
                    Quantity = 3,
                    AvailableStock = 5,
                    IsProductActive = true
                }
            }
        };
    }

    [Fact]
    public void EmptyCart_ShouldHaveZeroTotals()
    {
        var cart = new CartDto();

        Assert.Empty(cart.Items);
        Assert.Equal(0, cart.TotalItems);
        Assert.Equal(0L, cart.TotalQuantity);
        Assert.Equal(0m, cart.Subtotal);
        Assert.Equal(0m, cart.DiscountAmount);
        Assert.Equal(0m, cart.TotalAmount);
        Assert.False(cart.HasUnavailableItems);
    }

    [Fact]
    public void TotalItems_ShouldCountDistinctCartItems()
    {
        var cart = CreateCart();

        Assert.Equal(2, cart.TotalItems);
    }

    [Fact]
    public void TotalQuantity_ShouldSumAllQuantities()
    {
        var cart = CreateCart();

        Assert.Equal(5L, cart.TotalQuantity);
    }

    [Fact]
    public void Subtotal_ShouldBeCalculatedBeforeDiscount()
    {
        var cart = CreateCart();

        Assert.Equal(3500m, cart.Subtotal);
    }

    [Fact]
    public void DiscountAmount_ShouldSumAllDiscounts()
    {
        var cart = CreateCart();

        Assert.Equal(400m, cart.DiscountAmount);
    }

    [Fact]
    public void TotalAmount_ShouldIncludeDiscounts()
    {
        var cart = CreateCart();

        Assert.Equal(3100m, cart.TotalAmount);
    }

    [Fact]
    public void AvailableItems_ShouldNotMarkCartUnavailable()
    {
        var cart = CreateCart();

        Assert.False(cart.HasUnavailableItems);
    }

    [Fact]
    public void InactiveProduct_ShouldMarkCartUnavailable()
    {
        var cart = CreateCart();

        cart.Items[0].IsProductActive = false;

        Assert.True(cart.HasUnavailableItems);
    }

    [Fact]
    public void InsufficientStock_ShouldMarkCartUnavailable()
    {
        var cart = CreateCart();

        cart.Items[0].AvailableStock = 1;

        Assert.True(cart.HasUnavailableItems);
    }

    [Fact]
    public void TotalQuantity_ShouldSupportLargeValues()
    {
        var cart = new CartDto
        {
            Items = new List<CartItemDto>
            {
                new CartItemDto
                {
                    Quantity = int.MaxValue
                },
                new CartItemDto
                {
                    Quantity = int.MaxValue
                }
            }
        };

        Assert.Equal(4294967294L, cart.TotalQuantity);
    }
}