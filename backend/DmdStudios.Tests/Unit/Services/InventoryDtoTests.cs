using DmdStudios.Application.DTOs.Inventories;

namespace DmdStudios.Tests.Unit.Services;

public class InventoryDtoTests
{
    [Theory]
    [InlineData(10, 3, false)]
    [InlineData(4, 3, false)]
    [InlineData(3, 3, true)]
    [InlineData(2, 3, true)]
    [InlineData(0, 3, true)]
    [InlineData(0, 0, true)]
    [InlineData(1, 0, false)]
    public void IsLowStock_ShouldBeCalculatedCorrectly(
        int quantity,
        int minimumStock,
        bool expected)
    {
        var inventory = new InventoryDto
        {
            Quantity = quantity,
            MinimumStock = minimumStock
        };

        Assert.Equal(expected, inventory.IsLowStock);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(10, false)]
    [InlineData(100, false)]
    public void IsOutOfStock_ShouldBeCalculatedCorrectly(
        int quantity,
        bool expected)
    {
        var inventory = new InventoryDto
        {
            Quantity = quantity
        };

        Assert.Equal(expected, inventory.IsOutOfStock);
    }

    [Fact]
    public void EmptyStock_ShouldBeLowAndOutOfStock()
    {
        var inventory = new InventoryDto
        {
            Quantity = 0,
            MinimumStock = 3
        };

        Assert.True(inventory.IsLowStock);
        Assert.True(inventory.IsOutOfStock);
    }

    [Fact]
    public void HealthyStock_ShouldNotTriggerWarnings()
    {
        var inventory = new InventoryDto
        {
            Quantity = 20,
            MinimumStock = 5
        };

        Assert.False(inventory.IsLowStock);
        Assert.False(inventory.IsOutOfStock);
    }
}