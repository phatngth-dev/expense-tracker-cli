namespace ExpenseTracker.Application.Domain.Expenses;

#region Expense
/// <summary>
/// A single expense entry. Immutable: updates create a new instance via
/// <c>with</c>, so cached instances can be shared safely without cloning.
/// </summary>
public sealed record Expense
{
    public int Id { get; init; }

    public string Description { get; init; } = string.Empty;

    public decimal Amount { get; init; }

    public string Category { get; init; } = ExpenseConstraints.DefaultCategory;

    public DateOnly Date { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}
#endregion