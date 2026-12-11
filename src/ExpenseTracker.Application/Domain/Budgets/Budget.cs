namespace ExpenseTracker.Application.Domain.Budgets;

#region Budget
/// <summary>
/// A monthly spending limit. Immutable: updates create a new instance via
/// <c>with</c>, so cached instances can be shared safely without cloning.
/// </summary>
public sealed record Budget
{
    public int Year { get; init; }

    public int Month { get; init; }

    public decimal Amount { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime UpdatedAt { get; init; }
}
#endregion