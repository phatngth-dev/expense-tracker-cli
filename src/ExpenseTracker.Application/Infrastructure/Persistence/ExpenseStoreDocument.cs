namespace ExpenseTracker.Application.Infrastructure.Persistence;

#region ExpenseStoreDocument
/// <summary>
/// The on-disk document. A versioned object keeps expenses, budgets and the
/// next numeric expense ID together so a single write remains atomic.
/// Arrays written by older clients are still accepted when reading.
/// </summary>
public sealed class ExpenseStoreDocument
{
    public int Version { get; set; } = 1;

    public int NextExpenseId { get; set; } = 1;

    public List<Expense> Expenses { get; set; } = [];

    public List<Budget> Budgets { get; set; } = [];
}
#endregion