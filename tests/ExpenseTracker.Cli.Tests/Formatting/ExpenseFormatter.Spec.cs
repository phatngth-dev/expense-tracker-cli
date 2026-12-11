using AwesomeAssertions;

using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Cli.Formatting;

using Xunit;

namespace ExpenseTracker.Cli.Tests.Formatting;

#region ExpenseFormatter.Spec
public sealed class ExpenseFormatterSpec
{
    public static TheoryData<int, string> MonthCases => new()
    {
        { 1, "January" },
        { 8, "August" },
        { 12, "December" },
        { 0, "0" },
        { 13, "13" }
    };

    [Theory]
    [MemberData(nameof(MonthCases))]
    public void MonthName_ReturnsNameForValidMonthsAndNumberOtherwise(
        int month,
        string expected)
    {
        ExpenseFormatter.MonthName(month).Should().Be(expected);
    }

    [Theory]
    [InlineData(8, 2026, "August 2026")]
    [InlineData(12, 2025, "December 2025")]
    public void PeriodLabel_CombinesMonthAndYear(
        int month,
        int year,
        string expected)
    {
        ExpenseFormatter.PeriodLabel(month, year).Should().Be(expected);
    }

    [Theory]
    [InlineData(20, "$20")]
    [InlineData(20.5, "$20.5")]
    [InlineData(0, "$0")]
    public void Money_FormatsUsingInvariantCulture(
        decimal amount,
        string expected)
    {
        ExpenseFormatter.Money(amount).Should().Be(expected);
    }

    [Fact]
    public void WriteTable_WithExpenses_WritesHeaderAndRows()
    {
        using var output = new StringWriter();

        ExpenseFormatter.WriteTable(
            [
                new Expense
                {
                    Id = 1,
                    Description = "Lunch",
                    Amount = 20m,
                    Category = "Food",
                    Date = new DateOnly(2026, 8, 6)
                }
            ],
            output);

        var text = output.ToString();

        text.Should().Contain("ID");
        text.Should().Contain("Lunch");
        text.Should().Contain("Food");
        text.Should().Contain("$20");
    }

    [Fact]
    public void WriteTable_WithNoExpenses_WritesSuccessMessage()
    {
        using var output = new StringWriter();

        ExpenseFormatter.WriteTable([], output);

        output.ToString().Trim().Should().Be("[SUCCESS] No expenses found.");
    }

    [Fact]
    public void WriteBudgets_WithBudgets_WritesHeaderAndRows()
    {
        using var output = new StringWriter();

        ExpenseFormatter.WriteBudgets(
            [new Budget { Year = 2026, Month = 8, Amount = 100m }],
            output);

        var text = output.ToString();

        text.Should().Contain("YEAR");
        text.Should().Contain("August");
        text.Should().Contain("$100");
    }

    [Fact]
    public void WriteBudgets_WithNoBudgets_WritesSuccessMessage()
    {
        using var output = new StringWriter();

        ExpenseFormatter.WriteBudgets([], output);

        output.ToString().Trim().Should().Be("[SUCCESS] No budgets found.");
    }

    public static TheoryData<SummarizeExpenses.ExpenseSummary, int, string> SummaryCases => new()
    {
        {
            new SummarizeExpenses.ExpenseSummary(30m, 2, [], null, null, null, null, false),
            2026,
            "Total expenses: $30"
        },
        {
            new SummarizeExpenses.ExpenseSummary(30m, 2, [], 8, 2026, null, null, false),
            2026,
            "Total expenses for August: $30"
        },
        {
            new SummarizeExpenses.ExpenseSummary(30m, 2, [], 8, 2025, null, null, false),
            2026,
            "Total expenses for August 2025: $30"
        },
        {
            new SummarizeExpenses.ExpenseSummary(30m, 2, [], null, 2025, null, null, false),
            2026,
            "Total expenses for 2025: $30"
        }
    };

    [Theory]
    [MemberData(nameof(SummaryCases))]
    public void WriteSummary_WritesExpectedPeriodLine(
        SummarizeExpenses.ExpenseSummary summary,
        int currentYear,
        string expectedLine)
    {
        using var output = new StringWriter();

        ExpenseFormatter.WriteSummary(summary, currentYear, output);

        output.ToString().Should().Contain(expectedLine);
        output.ToString().Should().Contain("Expense count: 2");
    }

    [Fact]
    public void WriteSummary_WithCategories_WritesCategoryTotals()
    {
        var summary = new SummarizeExpenses.ExpenseSummary(
            30m,
            2,
            [new SummarizeExpenses.CategorySummary("Food", 30m, 2)],
            null,
            null,
            null,
            null,
            false);
        using var output = new StringWriter();

        ExpenseFormatter.WriteSummary(summary, 2026, output);

        output.ToString().Should().Contain("Totals by category:");
        output.ToString().Should().Contain("Food");
    }

    [Fact]
    public void WriteSummary_WithBudgetRemaining_WritesRemainingLine()
    {
        var summary = new SummarizeExpenses.ExpenseSummary(
            30m,
            2,
            [],
            8,
            2026,
            new Budget { Year = 2026, Month = 8, Amount = 100m },
            70m,
            false);
        using var output = new StringWriter();

        ExpenseFormatter.WriteSummary(summary, 2026, output);

        output.ToString().Should().Contain(
            "Budget: $100 (remaining: $70)");
    }

    [Fact]
    public void WriteSummary_WithExceededBudget_WritesWarningLine()
    {
        var summary = new SummarizeExpenses.ExpenseSummary(
            30m,
            2,
            [],
            8,
            2026,
            new Budget { Year = 2026, Month = 8, Amount = 20m },
            -10m,
            true);
        using var output = new StringWriter();

        ExpenseFormatter.WriteSummary(summary, 2026, output);

        output.ToString().Should().Contain(
            "[WARNING] Budget exceeded by $10 (budget: $20, spent: $30).");
    }
}
#endregion