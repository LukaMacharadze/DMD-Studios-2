using DmdStudios.Application.Common.Models;

namespace DmdStudios.Tests.Unit.Common;

public class PagedResultTests
{
    [Theory]
    [InlineData(0, 12, 0)]
    [InlineData(1, 12, 1)]
    [InlineData(12, 12, 1)]
    [InlineData(13, 12, 2)]
    [InlineData(100, 10, 10)]
    [InlineData(101, 10, 11)]
    [InlineData(100, 0, 0)]
    [InlineData(100, -1, 0)]
    public void TotalPages_ShouldBeCalculatedCorrectly(
        int totalCount,
        int pageSize,
        int expected)
    {
        var result = new PagedResult<int>
        {
            TotalCount = totalCount,
            PageSize = pageSize,
            PageNumber = 1
        };

        Assert.Equal(expected, result.TotalPages);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(5, true)]
    public void HasPreviousPage_ShouldBeCorrect(
        int pageNumber,
        bool expected)
    {
        var result = new PagedResult<int>
        {
            PageNumber = pageNumber,
            PageSize = 10,
            TotalCount = 50
        };

        Assert.Equal(expected, result.HasPreviousPage);
    }

    [Theory]
    [InlineData(1, 50, true)]
    [InlineData(4, 50, true)]
    [InlineData(5, 50, false)]
    [InlineData(6, 50, false)]
    [InlineData(1, 0, false)]
    public void HasNextPage_ShouldBeCorrect(
        int pageNumber,
        int totalCount,
        bool expected)
    {
        var result = new PagedResult<int>
        {
            PageNumber = pageNumber,
            PageSize = 10,
            TotalCount = totalCount
        };

        Assert.Equal(expected, result.HasNextPage);
    }

    [Fact]
    public void Items_ShouldBeEmptyByDefault()
    {
        var result = new PagedResult<int>();

        Assert.NotNull(result.Items);
        Assert.Empty(result.Items);
    }

    [Fact]
    public void Items_ShouldContainProvidedValues()
    {
        var result = new PagedResult<int>
        {
            Items = new[] { 1, 2, 3 },
            PageNumber = 1,
            PageSize = 3,
            TotalCount = 3
        };

        Assert.Equal(3, result.Items.Count);
        Assert.Equal(new[] { 1, 2, 3 }, result.Items);
        Assert.Equal(1, result.TotalPages);
        Assert.False(result.HasPreviousPage);
        Assert.False(result.HasNextPage);
    }
}