using AwesomeAssertions;

using Xunit;

namespace ExpenseTracker.Cli.Tests;

#region ExpenseTrackerCli.Spec
public sealed class ExpenseTrackerCliSpec
{
    [Fact]
    public async Task HelpCommand_PrintsUsage()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("help");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Usage:");
        result.Output.Should().Contain("expense-cli add");
        result.Output.Should().Contain("EXPENSETRACKER_DATA_FILE");
    }

    [Fact]
    public async Task NoArguments_PrintsUsage()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync();

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Usage:");
    }

    [Fact]
    public async Task HelpOption_PrintsUsage()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("--help");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Usage:");
    }

    [Theory]
    [InlineData("add")]
    [InlineData("list")]
    [InlineData("update")]
    [InlineData("delete")]
    [InlineData("summary")]
    [InlineData("export")]
    [InlineData("budget")]
    [InlineData("storage")]
    [InlineData("help")]
    public void Parse_KnownCommand_ResolvesCommand(string commandName)
    {
        var context = new CliTestContext();

        var parseResult = context.Cli.RootCommand.Parse([commandName]);

        parseResult.CommandResult.Command.Name.Should().Be(commandName);
    }

    [Fact]
    public void Parse_BudgetSetCommand_ResolvesSubcommand()
    {
        var context = new CliTestContext();

        var parseResult = context.Cli.RootCommand.Parse(
            ["budget", "set", "--month", "8", "--amount", "500"]);

        parseResult.Errors.Should().BeEmpty();
        parseResult.CommandResult.Command.Name.Should().Be("set");
    }

    [Fact]
    public void Parse_UnknownCommand_HasErrors()
    {
        var context = new CliTestContext();

        var parseResult = context.Cli.RootCommand.Parse(["archive"]);

        parseResult.Errors.Should().NotBeEmpty();
    }
}
#endregion