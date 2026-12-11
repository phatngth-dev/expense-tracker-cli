namespace ExpenseTracker.Application.Domain.Budgets;

#region BudgetValidation
/// <summary>
/// Validation rules owned by the monthly budget resource.
/// </summary>
public static class BudgetValidation
{
    public static ErrorOr<Success> ValidateAmount(decimal amount)
    {
        return amount switch
        {
            <= 0 => BudgetErrors.Amount.Positive.Error,
            > BudgetConstraints.Amount.Maximum =>
                BudgetErrors.Amount.MaximumExceeded.Error,
            _ when decimal.Round(
                amount,
                BudgetConstraints.Amount.DecimalPlaces) != amount =>
                BudgetErrors.Amount.Precision.Error,
            _ => Result.Success
        };
    }
}
#endregion