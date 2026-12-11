using System.CommandLine;

using ExpenseTracker.Cli.Commands;
using ExpenseTracker.Cli.Messages;

namespace ExpenseTracker.Cli;

#region ExpenseTrackerCli.Budgets
public sealed partial class ExpenseTrackerCli
{
    private Command BuildBudgetCommand()
    {
        var command = new Command(
            "budget",
            "Set, list or remove a monthly budget.");

        var setCommand = new Command(
            "set",
            "Set or replace the budget for a month.");

        var setMonthOption = new Option<string>("--month")
        {
            Description = "Budget month (1-12)."
        };

        var setYearOption = new Option<string>("--year")
        {
            Description = "Budget year. Defaults to the current year."
        };

        var setAmountOption = new Option<string>("--amount", "-a")
        {
            Description = "Budget amount, greater than zero."
        };

        setCommand.Options.Add(setMonthOption);
        setCommand.Options.Add(setYearOption);
        setCommand.Options.Add(setAmountOption);

        setCommand.SetAction((parseResult, cancellationToken) =>
            _commandHandler.SetBudgetAsync(
                parseResult.GetValue(setMonthOption),
                parseResult.GetValue(setYearOption),
                parseResult.GetValue(setAmountOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        command.Subcommands.Add(setCommand);

        var listCommand = new Command("list", "List configured budgets.");

        var listYearOption = new Option<string>("--year")
        {
            Description = "Only list budgets for this year."
        };

        listCommand.Options.Add(listYearOption);

        listCommand.SetAction((parseResult, cancellationToken) =>
            _commandHandler.ListBudgetsAsync(
                parseResult.GetValue(listYearOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        command.Subcommands.Add(listCommand);

        var removeCommand = new Command(
            "remove",
            "Remove the budget for a month.");

        var removeMonthOption = new Option<string>("--month")
        {
            Description = "Budget month (1-12)."
        };

        var removeYearOption = new Option<string>("--year")
        {
            Description = "Budget year. Defaults to the current year."
        };

        removeCommand.Options.Add(removeMonthOption);
        removeCommand.Options.Add(removeYearOption);

        removeCommand.SetAction((parseResult, cancellationToken) =>
            _commandHandler.RemoveBudgetAsync(
                parseResult.GetValue(removeMonthOption),
                parseResult.GetValue(removeYearOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        command.Subcommands.Add(removeCommand);

        return command;
    }
}
#endregion