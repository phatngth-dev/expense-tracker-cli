using AwesomeAssertions;

using Xunit;

namespace ExpenseTracker.Cli.Tests.Messages;

#region MessageLabels.Spec
public sealed class MessageLabelsSpec
{
    [Fact]
    public async Task AddSuccess_IsPrefixedWithSuccessLabel()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20");

        result.ExitCode.Should().Be(0);
        result.Output.Should().StartWith("[SUCCESS] ");
    }

    [Fact]
    public async Task ValidationFailure_IsPrefixedWithErrorLabel()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "0");

        result.ExitCode.Should().Be(1);
        result.Error.Should().StartWith("[ERROR] ");
    }

    [Fact]
    public async Task InvalidMonth_IsPrefixedWithUsageLabel()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("summary", "--month", "13");

        result.ExitCode.Should().Be(2);
        result.Error.Should().StartWith("[USAGE] ");
    }

    [Fact]
    public async Task InvalidExpenseId_IsPrefixedWithUsageLabel()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("delete", "--id", "abc");

        result.ExitCode.Should().Be(2);
        result.Error.Should().StartWith("[USAGE] ");
    }

    [Fact]
    public async Task EmptyList_IsPrefixedWithSuccessLabel()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("list");

        result.ExitCode.Should().Be(0);
        result.Output.Should().StartWith("[SUCCESS] No expenses found.");
    }

    [Fact]
    public async Task ExceededBudget_IsPrefixedWithWarningLabel()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--date",
            "2026-08-06");
        await context.RunAsync(
            "budget",
            "set",
            "--month",
            "8",
            "--amount",
            "10");

        var result = await context.RunAsync("summary", "--month", "8");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("[WARNING] ");
    }
}
#endregion