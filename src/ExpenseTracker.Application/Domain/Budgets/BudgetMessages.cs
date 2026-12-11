namespace ExpenseTracker.Application.Domain.Budgets;

#region BudgetMessages
/// <summary>
/// User-facing messages owned by the monthly budget resource.
/// </summary>
public static class BudgetMessages
{
    public const string BudgetRemaining =
        "Budget: {0} (remaining: {1})";

    public const string BudgetExceeded =
        "Budget exceeded by {0} (budget: {1}, spent: {2}).";

    public const string BudgetSet =
        "Budget for {0} set to {1}.";

    public const string BudgetRemoved =
        "Budget for {0} removed.";

    public const string NoBudgetsFound =
        "No budgets found.";
}
#endregion