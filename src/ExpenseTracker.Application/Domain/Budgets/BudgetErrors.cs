using ExpenseTracker.Application.Domain.Budgets;
namespace ExpenseTracker.Application.Domain.Budgets;

#region BudgetErrors
/// <summary>
/// Validation errors owned by the monthly budget resource.
/// </summary>
public static class BudgetErrors
{
    public static class Amount
    {
        public static class Positive
        {
            public static Error Error => Error.Validation(
                code: "budget.amount.positive",
                description: "The budget amount must be greater than zero.");
        }

        public static class Precision
        {
            public static Error Error => Error.Validation(
                code: "budget.amount.precision",
                description: $"The budget amount cannot have more than {BudgetConstraints.Amount.DecimalPlaces} decimal places.");
        }

        public static class MaximumExceeded
        {
            public static Error Error => Error.Validation(
                code: "budget.amount.maximum",
                description: $"The budget amount cannot exceed {BudgetConstraints.Amount.Maximum}.");
        }
    }
    public static class Repository
    {
        public static Error BudgetRequired => Error.Validation(
            code: "budget.required",
            description: "Budget cannot be null.");

        public static Error BudgetNotFound(int year, int month) => Error.NotFound(
            code: "budget.not-found",
            description: $"No budget is set for {month:D2}/{year}.");
    }

}
#endregion