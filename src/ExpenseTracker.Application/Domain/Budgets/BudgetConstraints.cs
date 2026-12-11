using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Application.Domain.Budgets;

#region BudgetConstraints
/// <summary>
/// Business limits for monthly budgets.
/// </summary>
public static class BudgetConstraints
{
    public static class Amount
    {
        public const decimal Maximum = ExpenseConstraints.Amount.Maximum;
        public const int DecimalPlaces = ExpenseConstraints.Amount.DecimalPlaces;
    }
}
#endregion