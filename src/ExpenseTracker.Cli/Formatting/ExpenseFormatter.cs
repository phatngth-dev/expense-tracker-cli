using System.Globalization;

using ExpenseTracker.Application.Common.Messages;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Expenses;

namespace ExpenseTracker.Cli.Formatting;

#region ExpenseFormatter
/// <summary>
/// Renders domain values for the command line.
/// </summary>
public static class ExpenseFormatter
{
    public const string CurrencySymbol = "$";

    private const int IdWidth = 4;
    private const int DateWidth = 10;
    private const int DescriptionWidth = 28;
    private const int CategoryWidth = 16;
    private const int AmountWidth = 12;

    public static string Money(decimal amount)
    {
        return string.Concat(
            CurrencySymbol,
            amount.ToString("0.##", CultureInfo.InvariantCulture));
    }

    public static string MonthName(int month)
    {
        return month switch
        {
            < 1 or > 12 => month.ToString(CultureInfo.InvariantCulture),
            _ => CultureInfo.InvariantCulture.DateTimeFormat
                .GetMonthName(month)
        };
    }

    public static string PeriodLabel(int month, int year)
    {
        return string.Concat(
            MonthName(month),
            " ",
            year.ToString(CultureInfo.InvariantCulture));
    }

    public static void WriteTable(
        IReadOnlyList<Expense> expenses,
        TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(expenses);
        ArgumentNullException.ThrowIfNull(output);

        switch (expenses.Count)
        {
            case 0:
                {
                    output.WriteLine(MessageFormatter.Format(
                        OutputLabels.CliStatusCodes.Success,
                        ExpenseMessages.NoExpensesFound));

                    return;
                }
        }

        var format =
            "{0,-" + IdWidth + "}  " +
            "{1,-" + DateWidth + "}  " +
            "{2,-" + DescriptionWidth + "}  " +
            "{3,-" + CategoryWidth + "}  " +
            "{4," + AmountWidth + "}";

        output.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            format,
            "ID",
            "DATE",
            "DESCRIPTION",
            "CATEGORY",
            "AMOUNT"));

        output.WriteLine(string.Join(
            "  ",
            new string('-', IdWidth),
            new string('-', DateWidth),
            new string('-', DescriptionWidth),
            new string('-', CategoryWidth),
            new string('-', AmountWidth)));

        foreach (var expense in expenses)
        {
            output.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                format,
                expense.Id,
                expense.Date.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture),
                expense.Description,
                expense.Category,
                Money(expense.Amount)));
        }
    }

    public static void WriteBudgets(
        IReadOnlyList<Budget> budgets,
        TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(budgets);
        ArgumentNullException.ThrowIfNull(output);

        switch (budgets.Count)
        {
            case 0:
                {
                    output.WriteLine(MessageFormatter.Format(
                        OutputLabels.CliStatusCodes.Success,
                        BudgetMessages.NoBudgetsFound));

                    return;
                }
        }

        var format = "{0,-6}  {1,-12}  {2,12}";

        output.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            format,
            "YEAR",
            "MONTH",
            "BUDGET"));

        output.WriteLine(string.Join(
            "  ",
            new string('-', 6),
            new string('-', 12),
            new string('-', 12)));

        foreach (var budget in budgets)
        {
            output.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                format,
                budget.Year,
                MonthName(budget.Month),
                Money(budget.Amount)));
        }
    }

    public static void WriteSummary(
        SummarizeExpenses.ExpenseSummary summary,
        int currentYear,
        TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(summary);
        ArgumentNullException.ThrowIfNull(output);

        var total = Money(summary.Total);

        var periodLine = (summary.Month, summary.Year) switch
        {
            ({ } month, { } year) when year == currentYear =>
                string.Format(
                    CultureInfo.InvariantCulture,
                    SummaryMessages.TotalExpensesForMonth,
                    MonthName(month),
                    total),
            ({ } month, { } year) =>
                string.Format(
                    CultureInfo.InvariantCulture,
                    SummaryMessages.TotalExpensesForMonthYear,
                    MonthName(month),
                    year,
                    total),
            (null, { } year) =>
                string.Format(
                    CultureInfo.InvariantCulture,
                    SummaryMessages.TotalExpensesForYear,
                    year,
                    total),
            _ => string.Format(
                CultureInfo.InvariantCulture,
                SummaryMessages.TotalExpenses,
                total)
        };

        output.WriteLine(periodLine);

        output.WriteLine(string.Format(
            CultureInfo.InvariantCulture,
            SummaryMessages.ExpenseCount,
            summary.Count));

        switch (summary.ByCategory.Count)
        {
            case > 0:
                {
                    output.WriteLine(
                        SummaryMessages.CategorySummaryHeader);

                    foreach (var category in summary.ByCategory)
                    {
                        output.WriteLine(string.Format(
                            CultureInfo.InvariantCulture,
                            SummaryMessages.CategorySummaryLine,
                            category.Category,
                            Money(category.Total)));
                    }
                    break;
                }
        }

        switch (summary.Budget)
        {
            case null:
                return;
            case { } budget when summary.BudgetExceeded:
                output.WriteLine(MessageFormatter.FormatWarning(
                    BudgetMessages.BudgetExceeded,
                    Money(summary.Total - budget.Amount),
                    Money(budget.Amount),
                    Money(summary.Total)));
                return;
            case { } budget:
                output.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    BudgetMessages.BudgetRemaining,
                    Money(budget.Amount),
                    Money(summary.Remaining ?? 0)));
                return;
        }
    }
}
#endregion