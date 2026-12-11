using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Budgets;

#region RemoveBudget
public static class RemoveBudget
{
    public sealed record Request(int? Year, int Month);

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

        public Task<ErrorOr<Deleted>> HandleAsync(
            Request? request,
            CancellationToken cancellationToken = default)
        {
            var year = request?.Year ?? _timeProvider.GetLocalNow().Year;
            var month = request?.Month ?? 0;

            return ValidateRequest(request)
                .Then(_ => (Year: year, Month: month))
                .ThenAsync(key =>
                    _budgetRepository.DeleteBudgetAsync(
                        key.Year,
                        key.Month,
                        cancellationToken))
                .ThenDo(_ => _logger.LogBudgetDeleteSuccess(year, month))
                .ElseDo(errors =>
                    _logger.LogBudgetDeleteFailure(
                        year,
                        month,
                        string.Join(
                            "; ",
                            errors.Select(error => error.Description))));
        }

        public static ErrorOr<Success> ValidateRequest(Request? request)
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
    }
}
#endregion