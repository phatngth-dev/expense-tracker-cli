namespace ExpenseTracker.Application.Domain.Budgets;

#region IBudgetRepository
/// <summary>
/// Monthly budget persistence contract, owned by the budget domain resource.
/// </summary>
public interface IBudgetRepository
{
    Task<ErrorOr<List<Budget>>> GetBudgetsAsync(
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Budget?>> FindBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Budget>> SetBudgetAsync(
        Budget budget,
        CancellationToken cancellationToken = default);

    Task<ErrorOr<Deleted>> DeleteBudgetAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default);
}
#endregion