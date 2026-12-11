using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Expenses;

#region SummarizeExpenses
public static class SummarizeExpenses
{
    public sealed record Request(int? Month, int? Year);

    public sealed record CategorySummary(string Category, decimal Total, int Count);

    public sealed record ExpenseSummary(
        decimal Total,
        int Count,
        IReadOnlyList<CategorySummary> ByCategory,
        int? Month,
        int? Year,
        Budget? Budget,
        decimal? Remaining,
        bool BudgetExceeded);

    public sealed class Handler
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly IBudgetRepository _budgetRepository;
        private readonly ILogger<Handler> _logger;
        private readonly TimeProvider _timeProvider;

        public Handler(
            IExpenseRepository expenseRepository,
            IBudgetRepository budgetRepository,
            ILogger<Handler> logger,
            TimeProvider timeProvider)
        {
            _expenseRepository = expenseRepository;
            _budgetRepository = budgetRepository;
            _logger = logger;
            _timeProvider = timeProvider;
        }

        public Task<ErrorOr<ExpenseSummary>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            return ValidateRequest(request)
                .ThenAsync(_ => BuildSummaryAsync(request, cancellationToken))
                .ThenDo(summary =>
                    _logger.LogExpenseSummarySuccess(
                        summary.Month,
                        summary.Year,
                        summary.Total,
                        summary.Count,
                        summary.BudgetExceeded))
                .ElseDo(errors => LogFailure(errors));
        }

        private async Task<ErrorOr<ExpenseSummary>> BuildSummaryAsync(
            Request request,
            CancellationToken cancellationToken)
        {
            var currentYear = _timeProvider.GetLocalNow().Year;
            var targetMonth = request.Month;
            var targetYear = targetMonth is not null
                ? request.Year ?? currentYear
                : request.Year;
            var filter = new ExpenseFilter(targetMonth, targetYear);

            var expensesResult = await _expenseRepository.GetAllAsync(
                filter,
                cancellationToken);

            return await expensesResult.ThenAsync(expenses =>
                BuildWithBudgetAsync(
                    expenses,
                    targetMonth,
                    targetYear,
                    cancellationToken));
        }

        private async Task<ErrorOr<ExpenseSummary>> BuildWithBudgetAsync(
            List<Expense> expenses,
            int? targetMonth,
            int? targetYear,
            CancellationToken cancellationToken)
        {
            if (targetMonth is null || targetYear is null)
            {
                return CreateSummary(
                    expenses,
                    targetMonth,
                    targetYear,
                    budget: null);
            }

            var budgetResult = await _budgetRepository.FindBudgetAsync(
                targetYear.Value,
                targetMonth.Value,
                cancellationToken);

            return budgetResult.Then(budget => CreateSummary(
                expenses,
                targetMonth,
                targetYear,
                budget));
        }

        private static ExpenseSummary CreateSummary(
            List<Expense> expenses,
            int? targetMonth,
            int? targetYear,
            Budget? budget)
        {
            var total = expenses.Sum(expense => expense.Amount);

            var byCategory = expenses
                .GroupBy(
                    expense => expense.Category,
                    StringComparer.OrdinalIgnoreCase)
                .Select(group => new CategorySummary(
                    group.Key,
                    group.Sum(expense => expense.Amount),
                    group.Count()))
                .OrderByDescending(summary => summary.Total)
                .ThenBy(summary => summary.Category, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var remaining = budget switch
            {
                null => (decimal?)null,
                _ => budget.Amount - total
            };

            var exceeded = budget switch
            {
                null => false,
                _ => total > budget.Amount
            };

            return new ExpenseSummary(
                total,
                expenses.Count,
                byCategory,
                targetMonth,
                targetYear,
                budget,
                remaining,
                exceeded);
        }

        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return request switch
            {
                null => RequestErrors.Required,
                _ => ValidateCore(request)
            };
        }

        private static ErrorOr<Success> ValidateCore(Request request)
        {
            return CalendarValidation.ValidateMonth(request.Month)
                        .Then(_ => CalendarValidation.ValidateYear(request.Year));
        }

        private void LogFailure(IEnumerable<Error> errors)
        {
            _logger.LogExpenseSummaryFailure(
                string.Join(
                    "; ",
                    errors.Select(error => error.Description)));
        }
    }
}
#endregion