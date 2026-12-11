using System.CommandLine;

using ExpenseTracker.Cli.Commands;
using ExpenseTracker.Cli.Messages;

namespace ExpenseTracker.Cli;

#region ExpenseTrackerCli
/// <summary>
/// Builds the <c>expense-cli</c> command tree and invokes it.
/// </summary>
public sealed partial class ExpenseTrackerCli
{
    public const string ExecutableName = "expense-cli";

    private readonly ExpenseCliCommandHandler _commandHandler;

    public ExpenseTrackerCli(ExpenseCliCommandHandler commandHandler)
    {
        _commandHandler = commandHandler;
        RootCommand = BuildCommandLine();
    }

    public RootCommand RootCommand { get; }

    /// <summary>
    /// Parses and runs the supplied arguments.
    /// </summary>
    public Task<int> InvokeAsync(
        string[] args,
        TextWriter? output = null,
        TextWriter? error = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(args);

        var invocationConfiguration = new InvocationConfiguration
        {
            Output = output ?? Console.Out,
            Error = error ?? Console.Error,
            EnableDefaultExceptionHandler = false
        };

        return RootCommand
            .Parse(args)
            .InvokeAsync(invocationConfiguration, cancellationToken);
    }

    // ================================================
    // COMMAND TREE
    // ================================================

    private RootCommand BuildCommandLine()
    {
        var rootCommand = new RootCommand(
            "A small command-line expense tracker backed by a JSON file.");

        rootCommand.Subcommands.Add(BuildAddCommand());
        rootCommand.Subcommands.Add(BuildListCommand());
        rootCommand.Subcommands.Add(BuildUpdateCommand());
        rootCommand.Subcommands.Add(BuildDeleteCommand());
        rootCommand.Subcommands.Add(BuildSummaryCommand());
        rootCommand.Subcommands.Add(BuildExportCommand());
        rootCommand.Subcommands.Add(BuildBudgetCommand());
        rootCommand.Subcommands.Add(BuildStorageCommand());
        rootCommand.Subcommands.Add(BuildHelpCommand());

        rootCommand.SetAction(parseResult =>
        {
            WriteUsage(parseResult.InvocationConfiguration.Output);
            return ExitCodes.Success;
        });

        return rootCommand;
    }

    private static Command BuildHelpCommand()
    {
        var command = new Command("help", "Show usage information.");

        command.SetAction(parseResult =>
        {
            WriteUsage(parseResult.InvocationConfiguration.Output);
            return ExitCodes.Success;
        });

        return command;
    }

    private static void WriteUsage(TextWriter output)
    {
        output.WriteLine(UsageText.Value);
    }
}
#endregion