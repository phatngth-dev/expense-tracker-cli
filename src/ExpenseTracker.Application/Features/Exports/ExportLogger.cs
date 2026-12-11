using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Exports;

#region ExportLogger
/// <summary>
/// Source-generated log messages for the CSV export feature.
/// </summary>
[ExcludeFromCodeCoverage]
public static partial class ExportLogger
{
    [LoggerMessage(
        EventId = 2015,
        Level = LogLevel.Information,
        Message = "Expenses exported successfully. Count: {Count}")]
    public static partial void LogExpenseExportSuccess(
        this ILogger logger,
        int count);

    [LoggerMessage(
        EventId = 2016,
        Level = LogLevel.Warning,
        Message = "Expense export failed. Errors: {Errors}")]
    public static partial void LogExpenseExportFailure(
        this ILogger logger,
        string errors);
}
#endregion