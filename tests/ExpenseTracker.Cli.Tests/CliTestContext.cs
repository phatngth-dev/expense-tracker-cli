using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Application.Features.Exports;
using ExpenseTracker.Cli.Commands;
using ExpenseTracker.Cli.Tests.Fakes;

using Microsoft.Extensions.Logging.Abstractions;

namespace ExpenseTracker.Cli.Tests;

#region CliTestContext
public sealed record InvocationResult(
    int ExitCode,
    string Output,
    string Error);

/// <summary>
/// Builds a fully wired <see cref="ExpenseTrackerCli"/> backed by an in-memory
/// repository and deterministic time.
/// </summary>
public sealed class CliTestContext
{
    private static readonly DateTimeOffset Now =
        new(2026, 8, 6, 12, 0, 0, TimeSpan.Zero);

    public CliTestContext()
    {
        Repository = new InMemoryExpenseRepository();

        var timeProvider = new TestTimeProvider(Now);

        var commandHandler = new ExpenseCliCommandHandler(
            new AddExpense.Handler(
                Repository,
                NullLogger<AddExpense.Handler>.Instance,
                timeProvider),
            new ListExpenses.Handler(
                Repository,
                NullLogger<ListExpenses.Handler>.Instance),
            new UpdateExpense.Handler(
                Repository,
                NullLogger<UpdateExpense.Handler>.Instance,
                timeProvider),
            new DeleteExpense.Handler(
                Repository,
                NullLogger<DeleteExpense.Handler>.Instance),
            new SummarizeExpenses.Handler(
                Repository, Repository,
                NullLogger<SummarizeExpenses.Handler>.Instance,
                timeProvider),
            new ExportExpenses.Handler(
                Repository,
                NullLogger<ExportExpenses.Handler>.Instance),
            new SetBudget.Handler(
                Repository,
                NullLogger<SetBudget.Handler>.Instance,
                timeProvider),
            new ListBudgets.Handler(Repository),
            new RemoveBudget.Handler(
                Repository,
                NullLogger<RemoveBudget.Handler>.Instance,
                timeProvider),
            Repository,
            timeProvider);

        Cli = new ExpenseTrackerCli(commandHandler);
    }

    public InMemoryExpenseRepository Repository { get; }

    public ExpenseTrackerCli Cli { get; }

    public async Task<InvocationResult> RunAsync(params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = await Cli.InvokeAsync(args, output, error);

        return new InvocationResult(
            exitCode,
            output.ToString(),
            error.ToString());
    }
}
#endregion