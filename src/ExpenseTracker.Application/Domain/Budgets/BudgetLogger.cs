using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Domain.Budgets;

#region BudgetLogger
/// <summary>
/// Source-generated log messages for monthly budget operations.
/// </summary>
[ExcludeFromCodeCoverage]
public static partial class BudgetLogger
{
    [LoggerMessage(
        EventId = 2011,
        Level = LogLevel.Information,
        Message = "Budget set successfully. Year: {Year}, Month: {Month}, Amount: {Amount}")]
    public static partial void LogBudgetSetSuccess(
        this ILogger logger,
        int year,
        int month,
        decimal amount);

    [LoggerMessage(
        EventId = 2012,
        Level = LogLevel.Warning,
        Message = "Budget set failed. Errors: {Errors}")]
    public static partial void LogBudgetSetFailure(
        this ILogger logger,
        string errors);

    [LoggerMessage(
        EventId = 2013,
        Level = LogLevel.Information,
        Message = "Budget deleted successfully. Year: {Year}, Month: {Month}")]
    public static partial void LogBudgetDeleteSuccess(
        this ILogger logger,
        int year,
        int month);

    [LoggerMessage(
        EventId = 2014,
        Level = LogLevel.Warning,
        Message = "Budget delete failed. Year: {Year}, Month: {Month}, Errors: {Errors}")]
    public static partial void LogBudgetDeleteFailure(
        this ILogger logger,
        int year,
        int month,
        string errors);
}
#endregion