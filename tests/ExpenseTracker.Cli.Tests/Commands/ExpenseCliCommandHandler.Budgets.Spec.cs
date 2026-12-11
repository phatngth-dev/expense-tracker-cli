using AwesomeAssertions;

using Xunit;

namespace ExpenseTracker.Cli.Tests.Commands;

#region ExpenseCliCommandHandler.Budgets.Spec
public sealed class ExpenseCliCommandHandlerBudgetsSpec
{
    [Fact]
    public async Task Set_WithValidInput_StoresBudget()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "budget",
            "set",
            "--month",
            "8",
            "--amount",
            "500");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain(
            "Budget for August 2026 set to $500.");

        context.Repository.Budgets.Should().ContainSingle()
            .Which.Amount.Should().Be(500m);
    }

    [Fact]
    public async Task Set_WithoutMonth_ReturnsUsageError()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "budget",
            "set",
            "--amount",
            "500");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain("--month is required.");
    }

    [Fact]
    public async Task List_WithNoBudgets_PrintsEmptyMessage()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("budget", "list");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("No budgets found.");
    }

    [Fact]
    public async Task List_WithBudgets_PrintsTableAndFiltersByYear()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "budget",
            "set",
            "--month",
            "8",
            "--amount",
            "500");
        await context.RunAsync(
            "budget",
            "set",
            "--month",
            "9",
            "--year",
            "2025",
            "--amount",
            "300");

        var result = await context.RunAsync(
            "budget",
            "list",
            "--year",
            "2025");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("September");
        result.Output.Should().Contain("$300");
        result.Output.Should().NotContain("$500");
    }

    [Fact]
    public async Task Remove_WithExistingBudget_DeletesBudget()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "budget",
            "set",
            "--month",
            "8",
            "--amount",
            "500");

        var result = await context.RunAsync(
            "budget",
            "remove",
            "--month",
            "8");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain(
            "Budget for August 2026 removed.");
        context.Repository.Budgets.Should().BeEmpty();
    }

    [Fact]
    public async Task Remove_WithMissingBudget_ReturnsFailure()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "budget",
            "remove",
            "--month",
            "8");

        result.ExitCode.Should().Be(1);
        result.Error.Should().Contain("No budget is set");
    }

    public static TheoryData<string[]> InvalidBudgetCommands => new()
    {
        new[] { "budget", "set", "--month", "13", "--amount", "100" },
        new[] { "budget", "set", "--month", "0", "--amount", "100" },
        new[] { "budget", "set", "--month", "8", "--year", "0", "--amount", "100" },
        new[] { "budget", "set", "--month", "8", "--amount", "abc" },
        new[] { "budget", "set", "--month", "8" },
        new[] { "budget", "list", "--year", "abc" },
        new[] { "budget", "remove", "--month", "13" },
        new[] { "budget", "remove", "--month", "0" },
        new[] { "budget", "remove", "--month", "8", "--year", "0" }
    };

    [Theory]
    [MemberData(nameof(InvalidBudgetCommands))]
    public async Task InvalidBudgetValues_ReturnUsageExitCode(string[] args)
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(args);

        result.ExitCode.Should().Be(2);
        result.Error.Should().StartWith("[USAGE] ");
    }
}
#endregion