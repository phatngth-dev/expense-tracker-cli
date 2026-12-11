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

#region ExpenseCliCommandHandler.Expenses
public sealed partial class ExpenseCliCommandHandler
{
    public async Task<int> AddAsync(
        string? description,
        string? amountValue,
        string? category,
        string? dateValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await ParseAddArguments(description, amountValue, category, dateValue)
            .MatchAsync(
                args => ExecuteAddAsync(args, output, error, cancellationToken),
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    private static ErrorOr<AddArguments> ParseAddArguments(
        string? description,
        string? amountValue,
        string? category,
        string? dateValue) =>
        ParseRequiredText(description, CliMessages.DescriptionRequired)
            .Then(validDescription => ParseAmount(amountValue)
                .Then(amount => ParseOptionalDate(dateValue)
                    .Then(date => new AddArguments(
                        validDescription,
                        amount,
                        category,
                        date))));

    private async Task<int> ExecuteAddAsync(
        AddArguments args,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        var result = await _addExpenseHandler.HandleAsync(
            new AddExpense.Request
            {
                Description = args.Description,
                Amount = args.Amount,
                Category = args.Category,
                Date = args.Date
            },
            cancellationToken);

        return result.Match(
            expense =>
            {
                WriteSuccess(
                    output,
                    ExpenseMessages.ExpenseAdded,
                    expense.Id);

                return ExitCodes.Success;
            },
            errors => WriteErrors(errors, error));
    }

    public async Task<int> ListAsync(
        string? monthValue,
        string? yearValue,
        string? category,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await BuildFilter(monthValue, yearValue, category)
            .MatchAsync(
                async filter =>
                {
                    var result = await _listExpensesHandler.HandleAsync(
                        new ListExpenses.Request(filter),
                        cancellationToken);

                    return result.Match(
                        expenses =>
                        {
                            ExpenseFormatter.WriteTable(expenses, output);
                            return ExitCodes.Success;
                        },
                        errors => WriteErrors(errors, error));
                },
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    public async Task<int> UpdateAsync(
        string? idValue,
        string? description,
        string? amountValue,
        string? category,
        string? dateValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await ParseUpdateArguments(
                idValue,
                description,
                amountValue,
                category,
                dateValue)
            .MatchAsync(
                request => ExecuteUpdateAsync(request, output, error, cancellationToken),
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    private static ErrorOr<UpdateExpense.Request> ParseUpdateArguments(
        string? idValue,
        string? description,
        string? amountValue,
        string? category,
        string? dateValue) =>
        ParseId(idValue).Then(id => ParseOptionalAmount(amountValue)
            .Then(amount => ParseOptionalDate(dateValue)
                .Then(date => HasAnyUpdateField(
                    description,
                    amountValue,
                    category,
                    dateValue) switch
                {
                    true => (ErrorOr<UpdateExpense.Request>)new UpdateExpense.Request(
                        id,
                        description,
                        amount,
                        category,
                        date),
                    false => UsageError(CliMessages.UpdateRequiresField)
                })));

    private static bool HasAnyUpdateField(
        string? description,
        string? amountValue,
        string? category,
        string? dateValue) =>
        (description, amountValue, category, dateValue) switch
        {
            (null, null, null, null) => false,
            _ => true
        };

    private async Task<int> ExecuteUpdateAsync(
        UpdateExpense.Request request,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        var result = await _updateExpenseHandler.HandleAsync(
            request,
            cancellationToken);

        return result.Match(
            expense =>
            {
                WriteSuccess(
                    output,
                    ExpenseMessages.ExpenseUpdated,
                    expense.Id);

                return ExitCodes.Success;
            },
            errors => WriteErrors(errors, error));
    }

    public async Task<int> DeleteAsync(
        string? idValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await ParseId(idValue)
            .MatchAsync(
                async expenseId =>
                {
                    var result = await _deleteExpenseHandler.HandleAsync(
                        new DeleteExpense.Request(expenseId),
                        cancellationToken);

                    return result.Match(
                        _ =>
                        {
                            WriteSuccess(
                                output,
                                ExpenseMessages.ExpenseDeleted,
                                expenseId);

                            return ExitCodes.Success;
                        },
                        errors => WriteErrors(errors, error));
                },
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    public async Task<int> SummaryAsync(
        string? monthValue,
        string? yearValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await BuildFilter(monthValue, yearValue, category: null)
            .MatchAsync(
                async filter =>
                {
                    var result = await _summarizeExpensesHandler.HandleAsync(
                        new SummarizeExpenses.Request(filter.Month, filter.Year),
                        cancellationToken);

                    return result.Match(
                        summary =>
                        {
                            ExpenseFormatter.WriteSummary(
                                summary,
                                _timeProvider.GetLocalNow().Year,
                                output);

                            return ExitCodes.Success;
                        },
                        errors => WriteErrors(errors, error));
                },
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    public async Task<int> ExportAsync(
        string? outputValue,
        string? monthValue,
        string? yearValue,
        string? category,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken = default)
    {
        return await BuildFilter(monthValue, yearValue, category)
            .MatchAsync(
                filter => ExecuteExportAsync(
                    filter,
                    outputValue,
                    output,
                    error,
                    cancellationToken),
                errors => Task.FromResult(WriteUsageErrors(errors, error)));
    }

    private async Task<int> ExecuteExportAsync(
        ExpenseFilter filter,
        string? outputValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        var result = await _exportExpensesHandler.HandleAsync(
            new ExportExpenses.Request(filter),
            cancellationToken);

        return await result.MatchAsync(
            exportResult => WriteExportFileAsync(
                exportResult,
                outputValue,
                output,
                error,
                cancellationToken),
            errors => Task.FromResult(WriteErrors(errors, error)));
    }

    private async Task<int> WriteExportFileAsync(
        ExportExpenses.Result exportResult,
        string? outputValue,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken)
    {
        var path = string.IsNullOrWhiteSpace(outputValue)
            ? "expenses.csv"
            : outputValue.Trim();

        try
        {
            var fullPath = Path.GetFullPath(path);
            var directory = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(
                fullPath,
                exportResult.Content,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
                cancellationToken);

            WriteSuccess(
                output,
                ExportMessages.Exported,
                exportResult.Count,
                fullPath);

            return ExitCodes.Success;
        }
        catch (Exception exception)
            when (exception is IOException or UnauthorizedAccessException)
        {
            return WriteFailure(error, exception.Message);
        }
    }
}
#endregion