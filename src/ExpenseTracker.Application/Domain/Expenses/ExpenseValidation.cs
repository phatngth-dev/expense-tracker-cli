namespace ExpenseTracker.Application.Domain.Expenses;

#region ExpenseValidation
/// <summary>
/// Validation rules owned by the expense resource.
/// </summary>
public static class ExpenseValidation
{
    public static string NormalizeCategory(string? category)
    {
        return string.IsNullOrWhiteSpace(category)
            ? ExpenseConstraints.DefaultCategory
            : category.Trim();
    }

    public static ErrorOr<Success> ValidateDescription(string? description)
    {
        var value = description?.Trim() ?? string.Empty;

        return value switch
        {
            { Length: 0 } => ExpenseErrors.Description.Required.Error,
            {
                Length: < ExpenseConstraints.Description.Min
                    or > ExpenseConstraints.Description.Max
            } => ExpenseErrors.Description.Length.Error,
            _ => Result.Success
        };
    }

    public static ErrorOr<Success> ValidateAmount(decimal amount)
    {
        return amount switch
        {
            <= 0 => ExpenseErrors.Amount.Positive.Error,
            > ExpenseConstraints.Amount.Maximum =>
                ExpenseErrors.Amount.MaximumExceeded.Error,
            _ when decimal.Round(
                amount,
                ExpenseConstraints.Amount.DecimalPlaces) != amount =>
                ExpenseErrors.Amount.Precision.Error,
            _ => Result.Success
        };
    }

    public static ErrorOr<Success> ValidateCategory(string? category)
    {
        return category switch
        {
            { } value when value.Trim().Length > ExpenseConstraints.Category.Max =>
                ExpenseErrors.Category.Length.Error,
            _ => Result.Success
        };
    }

    public static ErrorOr<Success> ValidateDate(DateOnly? date)
    {
        return date switch
        {
            null => Result.Success,
            { } value when value == default(DateOnly) =>
                ExpenseErrors.Date.Required.Error,
            _ => Result.Success
        };
    }
}
#endregion