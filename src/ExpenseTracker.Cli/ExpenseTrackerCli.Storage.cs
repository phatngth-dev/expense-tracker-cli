using System.CommandLine;

using ExpenseTracker.Cli.Commands;
using ExpenseTracker.Cli.Messages;

namespace ExpenseTracker.Cli;

#region ExpenseTrackerCli.Storage
public sealed partial class ExpenseTrackerCli
{
    private Command BuildStorageCommand()
    {
        var command = new Command(
            "storage",
            "Inspect or initialize the expense storage file.");

        command.SetAction(parseResult =>
            _commandHandler.ShowStorageInfo(
                parseResult.InvocationConfiguration.Output));

        var infoCommand = new Command(
            "info",
            "Show storage file information.");

        infoCommand.SetAction(parseResult =>
            _commandHandler.ShowStorageInfo(
                parseResult.InvocationConfiguration.Output));

        command.Subcommands.Add(infoCommand);

        var pathCommand = new Command(
            "path",
            "Print the resolved storage file path.");

        pathCommand.SetAction(parseResult =>
            _commandHandler.ShowStoragePath(
                parseResult.InvocationConfiguration.Output));

        command.Subcommands.Add(pathCommand);

        var initCommand = new Command(
            "init",
            "Create the storage directory and file if they are missing.");

        initCommand.SetAction((parseResult, cancellationToken) =>
            _commandHandler.InitStorageAsync(
                parseResult.InvocationConfiguration.Output,
                cancellationToken));

        command.Subcommands.Add(initCommand);

        return command;
    }
}
#endregion