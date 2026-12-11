using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Budgets;

#region SetBudget
public static class SetBudget
{
    public sealed record Request(int? Year, int Month, decimal Amount);

    public sealed class Handler
    {
        private readonly IBudgetRepository _budgetRepository;
        private readonly ILogger<Handler> _logger;
        private readonly TimeProvider _timeProvider;

        public Handler(
            IBudgetRepository budgetRepository,
            ILogger<Handler> logger,
            TimeProvider timeProvider)
        {
            _budgetRepository = budgetRepository;
            _logger = logger;
            _timeProvider = timeProvider;
        }

        public Task<ErrorOr<Budget>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            return ValidateRequest(request)
                .Then(_ => CreateBudget(request))
                .ThenAsync(budget =>
                    _budgetRepository.SetBudgetAsync(budget, cancellationToken))
                .ThenDo(saved =>
                    _logger.LogBudgetSetSuccess(
                        saved.Year,
                        saved.Month,
                        saved.Amount))
                .ElseDo(errors =>
                    _logger.LogBudgetSetFailure(
                        string.Join(
                            "; ",
                            errors.Select(error => error.Description))));
        }

        private Budget CreateBudget(Request request)
        {
            var now = _timeProvider.GetUtcNow().UtcDateTime;

            return new Budget
            {
                Year = request.Year ?? _timeProvider.GetLocalNow().Year,
                Month = request.Month,
                Amount = request.Amount,
                CreatedAt = now,
                UpdatedAt = now
            };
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
                        .Then(_ => CalendarValidation.ValidateYear(request.Year))
                        .Then(_ => BudgetValidation.ValidateAmount(request.Amount));
        }
    }
}
#endregion