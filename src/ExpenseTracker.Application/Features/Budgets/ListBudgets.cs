namespace ExpenseTracker.Application.Features.Budgets;

#region ListBudgets
public static class ListBudgets
{
    public sealed class Handler
    {
        private readonly IBudgetRepository _budgetRepository;

        public Handler(IBudgetRepository budgetRepository)
        {
            _budgetRepository = budgetRepository;
        }

        public Task<ErrorOr<List<Budget>>> HandleAsync(
            CancellationToken cancellationToken = default)
        {
            return _budgetRepository.GetBudgetsAsync(cancellationToken);
        }
    }
}
#endregion