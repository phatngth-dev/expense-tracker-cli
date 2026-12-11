using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Expenses;

#region ListExpenses
public static class ListExpenses
{
    public sealed record Request(ExpenseFilter Filter);

    public sealed class Handler
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ILogger<Handler> _logger;

        public Handler(
            IExpenseRepository expenseRepository,
            ILogger<Handler> logger)
        {
            _expenseRepository = expenseRepository;
            _logger = logger;
        }

        public Task<ErrorOr<List<Expense>>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            return ValidateRequest(request)
                .ThenAsync(_ =>
                    _expenseRepository.GetAllAsync(
                        request.Filter,
                        cancellationToken))
                .ThenDo(expenses =>
                    _logger.LogExpenseListSuccess(
                        request.Filter.Month,
                        request.Filter.Year,
                        request.Filter.Category,
                        expenses.Count))
                .ElseDo(errors =>
                    _logger.LogExpenseListFailure(
                        string.Join(
                            "; ",
                            errors.Select(error => error.Description))));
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
            return CalendarValidation.ValidateMonth(request.Filter.Month)
                        .Then(_ => CalendarValidation.ValidateYear(request.Filter.Year));
        }
    }
}
#endregion