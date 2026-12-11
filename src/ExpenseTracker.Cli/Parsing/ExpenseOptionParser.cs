using System.Globalization;

namespace ExpenseTracker.Cli.Parsing;

#region ExpenseOptionParser
/// <summary>
/// Parses the raw string values produced by System.CommandLine into the
/// strongly typed values used by the application layer. Parsing lives in the
/// CLI so the application only sees valid domain values.
/// </summary>
public static class ExpenseOptionParser
{
    public static bool TryParseId(string? value, out int id)
    {
        var success = int.TryParse(
            value,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out id) && id > 0;

        id = success switch
        {
            true => id,
            false => 0
        };

        return success;
    }

    public static bool TryParseAmount(string? value, out decimal amount)
    {
        return decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out amount);
    }

    public static bool TryParseMonth(string? value, out int month)
    {
        return int.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out month);
    }

    public static bool TryParseYear(string? value, out int year)
    {
        return int.TryParse(
                value,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out year);
    }

    public static bool TryParseDate(string? value, out DateOnly date)
    {
        return DateOnly.TryParseExact(
            value,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date);
    }
}
#endregion