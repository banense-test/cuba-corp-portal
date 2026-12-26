using CubaCorpPortal.Directory;
using Xunit;

namespace CubaCorpPortal.Tests;

/// <summary>CON-001: the closed list of exactly four values.</summary>
public class WorkerCategoryTests
{
    [Fact]
    public void The_list_holds_exactly_four_values()
    {
        Assert.Equal(4, Enum.GetValues<WorkerCategory>().Length);
    }

    [Theory]
    [InlineData("Full-time")]
    [InlineData("Part-time")]
    [InlineData("Contractor")]
    [InlineData("Intern")]
    public void Each_of_the_four_values_parses_and_round_trips(string text)
    {
        Assert.True(WorkerCategoryText.TryParse(text, out var category));
        Assert.Equal(text, WorkerCategoryText.ToText(category));
    }

    [Theory]
    [InlineData("Manager")]
    [InlineData("full-time")]
    [InlineData("")]
    [InlineData(null)]
    public void A_value_outside_the_closed_list_does_not_parse(string? text)
    {
        Assert.False(WorkerCategoryText.TryParse(text, out _));
    }

    [Fact]
    public void An_unknown_value_is_refused_on_parse()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => WorkerCategoryText.Parse("Manager"));
    }
}
