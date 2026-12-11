using System.Globalization;

namespace ExpenseTracker.Application.Common.Messages;

#region MessageFormatter
/// <summary>
/// Shared formatter for user-facing messages and warnings.
/// </summary>
public static class MessageFormatter
{
    public const string Error = "{0}";

    /// <summary>
    /// Formats a message and prefixes it with the label that matches the
    /// supplied process status code.
    /// </summary>
    public static string Format(
        int statusCode,
        string template,
        params object?[] arguments)
    {
        var message = string.Format(
            CultureInfo.InvariantCulture,
            template,
            arguments);

        return string.Concat(
            OutputLabels.ForStatusCode(statusCode),
            " ",
            message);
    }

    /// <summary>
    /// Formats a warning message with the warning label.
    /// </summary>
    public static string FormatWarning(
        string template,
        params object?[] arguments)
    {
        var message = string.Format(
            CultureInfo.InvariantCulture,
            template,
            arguments);

        return string.Concat(OutputLabels.Warning, " ", message);
    }
}
#endregion