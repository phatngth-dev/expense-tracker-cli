using System.CommandLine;

using ExpenseTracker.Cli.Commands;
using ExpenseTracker.Cli.Messages;

namespace ExpenseTracker.Cli;

#region ExpenseTrackerCli.Expenses
public sealed partial class ExpenseTrackerCli
{
    private Command BuildAddCommand()
    {
        var descriptionOption = new Option<string>("--description", "-d")
        {
            Description = "Expense description (1-120 characters)."
        };

        var amountOption = new Option<string>("--amount", "-a")
        {
            Description = "Expense amount, greater than zero."
        };

        var categoryOption = new Option<string>("--category", "-c")
        {
            Description = "Optional category. Defaults to 'general'."
        };

        var dateOption = new Option<string>("--date")
        {
            Description = "Optional expense date in yyyy-MM-dd. Defaults to today."
        };

        var command = new Command("add", "Add a new expense.");
        command.Options.Add(descriptionOption);
        command.Options.Add(amountOption);
        command.Options.Add(categoryOption);
        command.Options.Add(dateOption);

        command.SetAction((parseResult, cancellationToken) =>
            _commandHandler.AddAsync(
                parseResult.GetValue(descriptionOption),
                parseResult.GetValue(amountOption),
                parseResult.GetValue(categoryOption),
                parseResult.GetValue(dateOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        return command;
    }

    private Command BuildListCommand()
    {
        var monthOption = new Option<string>("--month")
        {
            Description = "Only show expenses from this month (1-12)."
        };

        var yearOption = new Option<string>("--year")
        {
            Description = "Only show expenses from this year."
        };

        var categoryOption = new Option<string>("--category", "-c")
        {
            Description = "Only show expenses in this category."
        };

        var command = new Command("list", "List expenses.");
        command.Options.Add(monthOption);
        command.Options.Add(yearOption);
        command.Options.Add(categoryOption);

        command.SetAction((parseResult, cancellationToken) =>
            _commandHandler.ListAsync(
                parseResult.GetValue(monthOption),
                parseResult.GetValue(yearOption),
                parseResult.GetValue(categoryOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        return command;
    }

    private Command BuildUpdateCommand()
    {
        var idOption = new Option<string>("--id", "-i")
        {
            Description = "ID of the expense to update."
        };

        var descriptionOption = new Option<string>("--description", "-d")
        {
            Description = "New expense description."
        };

        var amountOption = new Option<string>("--amount", "-a")
        {
            Description = "New expense amount."
        };

        var categoryOption = new Option<string>("--category", "-c")
        {
            Description = "New expense category."
        };

        var dateOption = new Option<string>("--date")
        {
            Description = "New expense date in yyyy-MM-dd."
        };

        var command = new Command(
            "update",
            "Update an expense description, amount, category and/or date.");
        command.Options.Add(idOption);
        command.Options.Add(descriptionOption);
        command.Options.Add(amountOption);
        command.Options.Add(categoryOption);
        command.Options.Add(dateOption);

        command.SetAction((parseResult, cancellationToken) =>
            _commandHandler.UpdateAsync(
                parseResult.GetValue(idOption),
                parseResult.GetValue(descriptionOption),
                parseResult.GetValue(amountOption),
                parseResult.GetValue(categoryOption),
                parseResult.GetValue(dateOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        return command;
    }

    private Command BuildDeleteCommand()
    {
        var idOption = new Option<string>("--id", "-i")
        {
            Description = "ID of the expense to delete."
        };

        var command = new Command("delete", "Delete an expense.");
        command.Options.Add(idOption);

        command.SetAction((parseResult, cancellationToken) =>
            _commandHandler.DeleteAsync(
                parseResult.GetValue(idOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        return command;
    }

    private Command BuildSummaryCommand()
    {
        var monthOption = new Option<string>("--month")
        {
            Description = "Summarise a specific month (1-12). Defaults to the current year."
        };

        var yearOption = new Option<string>("--year")
        {
            Description = "Summarise a specific year."
        };

        var command = new Command(
            "summary",
            "Show total expenses, optionally for a month or year.");
        command.Options.Add(monthOption);
        command.Options.Add(yearOption);

        command.SetAction((parseResult, cancellationToken) =>
            _commandHandler.SummaryAsync(
                parseResult.GetValue(monthOption),
                parseResult.GetValue(yearOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        return command;
    }

    private Command BuildExportCommand()
    {
        var outputOption = new Option<string>("--output", "-o")
        {
            Description = "CSV output path. Defaults to expenses.csv."
        };

        var monthOption = new Option<string>("--month")
        {
            Description = "Only export expenses from this month (1-12)."
        };

        var yearOption = new Option<string>("--year")
        {
            Description = "Only export expenses from this year."
        };

        var categoryOption = new Option<string>("--category", "-c")
        {
            Description = "Only export expenses in this category."
        };

        var command = new Command("export", "Export expenses to a CSV file.");
        command.Options.Add(outputOption);
        command.Options.Add(monthOption);
        command.Options.Add(yearOption);
        command.Options.Add(categoryOption);

        command.SetAction((parseResult, cancellationToken) =>
            _commandHandler.ExportAsync(
                parseResult.GetValue(outputOption),
                parseResult.GetValue(monthOption),
                parseResult.GetValue(yearOption),
                parseResult.GetValue(categoryOption),
                parseResult.InvocationConfiguration.Output,
                parseResult.InvocationConfiguration.Error,
                cancellationToken));

        return command;
    }
}
#endregion