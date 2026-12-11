using System.Globalization;
using System.Text;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Common.Messages;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Application.Features.Exports;
using ExpenseTracker.Cli.Formatting;
using ExpenseTracker.Cli.Messages;
using ExpenseTracker.Cli.Parsing;

namespace ExpenseTracker.Cli.Commands;

#region ExpenseCliCommandHandler
/// <summary>
/// Executes parsed CLI commands, renders the result and maps it to an exit code.
/// </summary>
public sealed partial class ExpenseCliCommandHandler
{
    private readonly AddExpense.Handler _addExpenseHandler;
    private readonly ListExpenses.Handler _listExpensesHandler;
    private readonly UpdateExpense.Handler _updateExpenseHandler;
    private readonly DeleteExpense.Handler _deleteExpenseHandler;
    private readonly SummarizeExpenses.Handler _summarizeExpensesHandler;
    private readonly ExportExpenses.Handler _exportExpensesHandler;
    private readonly SetBudget.Handler _setBudgetHandler;
    private readonly ListBudgets.Handler _listBudgetsHandler;
    private readonly RemoveBudget.Handler _removeBudgetHandler;
    private readonly IExpenseTrackerRepository _expenseRepository;
    private readonly TimeProvider _timeProvider;

    public ExpenseCliCommandHandler(
        AddExpense.Handler addExpenseHandler,
        ListExpenses.Handler listExpensesHandler,
        UpdateExpense.Handler updateExpenseHandler,
        DeleteExpense.Handler deleteExpenseHandler,
        SummarizeExpenses.Handler summarizeExpensesHandler,
        ExportExpenses.Handler exportExpensesHandler,
        SetBudget.Handler setBudgetHandler,
        ListBudgets.Handler listBudgetsHandler,
        RemoveBudget.Handler removeBudgetHandler,
        IExpenseTrackerRepository expenseRepository,
        TimeProvider timeProvider)
    {
        _addExpenseHandler = addExpenseHandler;
        _listExpensesHandler = listExpensesHandler;
        _updateExpenseHandler = updateExpenseHandler;
        _deleteExpenseHandler = deleteExpenseHandler;
        _summarizeExpensesHandler = summarizeExpensesHandler;
        _exportExpensesHandler = exportExpensesHandler;
        _setBudgetHandler = setBudgetHandler;
        _listBudgetsHandler = listBudgetsHandler;
        _removeBudgetHandler = removeBudgetHandler;
        _expenseRepository = expenseRepository;
        _timeProvider = timeProvider;
    }

    // ================================================
    // ADD
    // ================================================

    // ================================================
    // LIST
    // ================================================

    // ================================================
    // UPDATE
    // ================================================

    // ================================================
    // DELETE
    // ================================================

    // ================================================
    // SUMMARY
    // ================================================

    // ================================================
    // EXPORT
    // ================================================

    // ================================================
    // BUDGETS
    // ================================================

    // ================================================
    // STORAGE
    // ================================================

    // ================================================
    // HELPERS
    // ================================================

    private sealed record AddArguments(
        string Description,
        decimal Amount,
        string? Category,
        DateOnly? Date);

    private static void WriteDetail(
        TextWriter output,
        string template,
        object? value)
    {
        output.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            template,
            value));
    }

    private static Error UsageError(string template, params object?[] arguments) =>
        Error.Validation(
            code: "cli.usage",
            description: string.Format(
                CultureInfo.InvariantCulture,
                template,
                arguments));

    private static int WriteUsageErrors(IEnumerable<Error> errors, TextWriter error)
    {
        foreach (var current in errors)
        {
            error.WriteLine(MessageFormatter.Format(
                ExitCodes.Usage,
                MessageFormatter.Error,
                current.Description));
        }

        return ExitCodes.Usage;
    }

    private static ErrorOr<int> ParseId(string? value)
    {
        var success = ExpenseOptionParser.TryParseId(value, out var id);

        return success switch
        {
            true => (ErrorOr<int>)id,
            false => UsageError(CliMessages.InvalidExpenseId, value)
        };
    }

    private static ErrorOr<DateOnly?> ParseOptionalDate(string? value)
    {
        DateOnly parsed = default;
        var success = value is null ||
            ExpenseOptionParser.TryParseDate(value, out parsed);

        return (value, success) switch
        {
            (null, _) => (ErrorOr<DateOnly?>)(DateOnly?)null,
            (_, true) => (ErrorOr<DateOnly?>)parsed,
            _ => UsageError(CliMessages.InvalidDate, value)
        };
    }

    private static ErrorOr<int?> ParseMonth(string? value, bool required)
    {
        var parsed = 0;
        var success = value is not null &&
            ExpenseOptionParser.TryParseMonth(value, out parsed) &&
            parsed >= ExpenseConstraints.Month.Min &&
            parsed <= ExpenseConstraints.Month.Max;

        return (value, required, success) switch
        {
            (null, true, _) => UsageError(CliMessages.MonthRequired),
            (null, false, _) => (ErrorOr<int?>)(int?)null,
            (_, _, true) => (ErrorOr<int?>)parsed,
            _ => UsageError(CliMessages.InvalidMonth, value)
        };
    }

    private static ErrorOr<string> ParseRequiredText(string? value, string template) =>
        value switch
        {
            null => UsageError(template),
            { } text when string.IsNullOrWhiteSpace(text) => UsageError(template),
            { } text => (ErrorOr<string>)text
        };

    private static ErrorOr<decimal> ParseAmount(string? value)
    {
        var amount = 0m;
        var success = !string.IsNullOrWhiteSpace(value) &&
            ExpenseOptionParser.TryParseAmount(value, out amount);

        return (value, success) switch
        {
            (_, false) when string.IsNullOrWhiteSpace(value) =>
                UsageError(CliMessages.AmountRequired),
            (_, true) => (ErrorOr<decimal>)amount,
            _ => UsageError(CliMessages.InvalidAmount, value)
        };
    }

    private static ErrorOr<decimal?> ParseOptionalAmount(string? value)
    {
        var amount = 0m;
        var success = value is null ||
            ExpenseOptionParser.TryParseAmount(value, out amount);

        return (value, success) switch
        {
            (null, _) => (ErrorOr<decimal?>)(decimal?)null,
            (_, true) => (ErrorOr<decimal?>)amount,
            _ => UsageError(CliMessages.InvalidAmount, value)
        };
    }

    private static ErrorOr<int?> ParseYear(string? value)
    {
        var parsed = 0;
        var success = value is not null &&
            ExpenseOptionParser.TryParseYear(value, out parsed) &&
            parsed >= ExpenseConstraints.Year.Min &&
            parsed <= ExpenseConstraints.Year.Max;

        return (value, success) switch
        {
            (null, _) => (ErrorOr<int?>)(int?)null,
            (_, true) => (ErrorOr<int?>)parsed,
            _ => UsageError(CliMessages.InvalidYear, value)
        };
    }

    private static ErrorOr<ExpenseFilter> BuildFilter(
        string? monthValue,
        string? yearValue,
        string? category) =>
        ParseMonth(monthValue, required: false).Then(month =>
            ParseYear(yearValue).Then(year =>
                new ExpenseFilter(month, year, category)));

    private static void WriteSuccess(
        TextWriter output,
        string template,
        params object?[] arguments)
    {
        output.WriteLine(MessageFormatter.Format(
            ExitCodes.Success,
            template,
            arguments));
    }

    private static int WriteErrors(
        IEnumerable<Error> errors,
        TextWriter error)
    {
        foreach (var current in errors)
        {
            error.WriteLine(MessageFormatter.Format(
                ExitCodes.Failure,
                MessageFormatter.Error,
                current.Description));
        }

        return ExitCodes.Failure;
    }

    private static int WriteFailure(
        TextWriter error,
        string message)
    {
        error.WriteLine(MessageFormatter.Format(
            ExitCodes.Failure,
            MessageFormatter.Error,
            message));

        return ExitCodes.Failure;
    }

    private static int WriteUsageError(
        TextWriter error,
        string template,
        params object?[] arguments)
    {
        error.WriteLine(MessageFormatter.Format(
            ExitCodes.Usage,
            template,
            arguments));

        return ExitCodes.Usage;
    }
}
#endregion