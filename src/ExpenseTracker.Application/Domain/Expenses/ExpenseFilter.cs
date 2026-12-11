namespace ExpenseTracker.Application.Domain.Expenses;

#region ExpenseFilter
/// <summary>
/// Optional filters applied when listing or exporting expenses. A null value
/// means the filter is not applied.
/// </summary>
public sealed record ExpenseFilter(
    int? Month = null,
    int? Year = null,
    string? Category = null)
{
    public static ExpenseFilter All { get; } = new();

    public bool Matches(Expense expense)
    {
        return (Month, Year, Category) switch
        {
            ({ } month, _, _) when expense.Date.Month != month => false,
            (_, { } year, _) when expense.Date.Year != year => false,
            (_, _, { } category)
                when !string.IsNullOrWhiteSpace(category) &&
                !string.Equals(
                    expense.Category,
                    category.Trim(),
                    StringComparison.OrdinalIgnoreCase) => false,
            _ => true
        };
    }
}
#endregion