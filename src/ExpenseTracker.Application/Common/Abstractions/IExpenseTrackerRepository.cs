using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Application.Abstractions;

#region IExpenseTrackerRepository
/// <summary>
/// Composed facade over the per-resource repository contracts, plus the
/// storage file location. Used by presentation/storage concerns that need
/// the whole store; feature handlers depend only on their resource contract.
/// </summary>
public interface IExpenseTrackerRepository : IExpenseRepository, IBudgetRepository
{
    string FilePath { get; }
}
#endregion