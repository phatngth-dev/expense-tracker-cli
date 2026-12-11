namespace ExpenseTracker.Application.Common.Messages;

#region SummaryMessages
/// <summary>
/// Summary and reporting messages shared by the summary feature and the CLI.
/// </summary>
public static class SummaryMessages
{
    public const string TotalExpenses =
        "Total expenses: {0}";

    public const string TotalExpensesForMonth =
        "Total expenses for {0}: {1}";

    public const string TotalExpensesForMonthYear =
        "Total expenses for {0} {1}: {2}";

    public const string TotalExpensesForYear =
        "Total expenses for {0}: {1}";

    public const string ExpenseCount =
        "Expense count: {0}";

    public const string CategorySummaryHeader =
        "Totals by category:";

    public const string CategorySummaryLine =
        "  {0,-18} {1,12}";
}
#endregion