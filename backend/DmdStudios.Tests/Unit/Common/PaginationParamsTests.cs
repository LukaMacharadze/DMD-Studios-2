using DmdStudios.Application.Common.Models;

namespace DmdStudios.Tests.Unit.Common;

public class PaginationParamsTests
{
    [Fact]
    public void DefaultValues_ShouldBeCorrect()
    {
        var pagination = new PaginationParams();

        Assert.Equal(1, pagination.PageNumber);
        Assert.Equal(12, pagination.PageSize);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(1, 1)]
    [InlineData(5, 5)]
    [InlineData(100, 100)]
    public void PageNumber_ShouldRespectMinimum(
        int input,
        int expected)
    {
        var pagination = new PaginationParams
        {
            PageNumber = input
        };

        Assert.Equal(expected, pagination.PageNumber);
    }

    [Theory]
    [InlineData(-10, 1)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(12, 12)]
    [InlineData(50, 50)]
    [InlineData(100, 100)]
    [InlineData(101, 100)]
    [InlineData(1000, 100)]
    public void PageSize_ShouldRespectLimits(
        int input,
        int expected)
    {
        var pagination = new PaginationParams
        {
            PageSize = input
        };

        Assert.Equal(expected, pagination.PageSize);
    }
}