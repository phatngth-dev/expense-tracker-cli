using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Application.Domain.Common;

#region CalendarErrors
/// <summary>
/// Calendar validation errors shared by expense filters and monthly budgets.
/// </summary>
public static class CalendarErrors
{
    public static class Month
    {
        public static class InRange
        {
            public static Error Error => Error.Validation(
                code: "expense.month.invalid",
                description: $"The month must be between {ExpenseConstraints.Month.Min} and {ExpenseConstraints.Month.Max}.");
        }
    }

    public static class Year
    {
        public static class InRange
        {
            public static Error Error => Error.Validation(
                code: "expense.year.invalid",
                description: $"The year must be between {ExpenseConstraints.Year.Min} and {ExpenseConstraints.Year.Max}.");
        }
    }
}
#endregion