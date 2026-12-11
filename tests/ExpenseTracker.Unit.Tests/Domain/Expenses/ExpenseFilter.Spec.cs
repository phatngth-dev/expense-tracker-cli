using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Expenses;

using Xunit;

namespace ExpenseTracker.Unit.Tests.Domain.Expenses;

#region ExpenseFilter.Spec
public sealed class ExpenseFilterSpec
{
    private static readonly Expense Expense = new()
    {
        Id = 1,
        Description = "Lunch",
        Amount = 20m,
        Category = "Food",
        Date = new DateOnly(2026, 8, 6)
    };

    public static TheoryData<ExpenseFilter, bool> FilterCases => new()
    {
        { ExpenseFilter.All, true },
        { new ExpenseFilter(8), true },
        { new ExpenseFilter(7), false },
        { new ExpenseFilter(null, 2026), true },
        { new ExpenseFilter(null, 2025), false },
        { new ExpenseFilter(null, null, "food"), true },
        { new ExpenseFilter(null, null, "  FOOD  "), true },
        { new ExpenseFilter(null, null, "travel"), false },
        { new ExpenseFilter(null, null, "   "), true },
        { new ExpenseFilter(8, 2026, "Food"), true },
        { new ExpenseFilter(8, 2025, "Food"), false }
    };

    [Theory]
    [MemberData(nameof(FilterCases))]
    public void Matches_ReturnsExpectedResult(
        ExpenseFilter filter,
        bool expected)
    {
        filter.Matches(Expense).Should().Be(expected);
    }

    [Fact]
    public void All_ReturnsFilterWithNoCriteria()
    {
        ExpenseFilter.All.Month.Should().BeNull();
        ExpenseFilter.All.Year.Should().BeNull();
        ExpenseFilter.All.Category.Should().BeNull();
    }
}
#endregion