using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Application.Domain.Common;

#region CalendarValidation
/// <summary>
/// Month and year rules shared by expense filters and monthly budgets.
/// </summary>
public static class CalendarValidation
{
    public static ErrorOr<Success> ValidateMonth(int? month)
    {
        return month switch
        {
            null => Result.Success,
            { } value when value < ExpenseConstraints.Month.Min ||
                value > ExpenseConstraints.Month.Max =>
                CalendarErrors.Month.InRange.Error,
            _ => Result.Success
        };
    }

    public static ErrorOr<Success> ValidateYear(int? year)
    {
        return year switch
        {
            null => Result.Success,
            { } value when value < ExpenseConstraints.Year.Min ||
                value > ExpenseConstraints.Year.Max =>
                CalendarErrors.Year.InRange.Error,
            _ => Result.Success
        };
    }
}
#endregion