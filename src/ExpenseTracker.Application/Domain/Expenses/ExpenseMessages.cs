namespace ExpenseTracker.Application.Domain.Expenses;

#region ExpenseMessages
/// <summary>
/// User-facing messages owned by the expense resource.
/// </summary>
public static class ExpenseMessages
{
    public const string ExpenseAdded =
        "Expense added successfully (ID: {0}).";

    public const string NoExpensesFound =
        "No expenses found.";

    public const string ExpenseUpdated =
        "Expense {0} updated.";

    public const string ExpenseDeleted =
        "Expense deleted successfully (ID: {0}).";
}
#endregion