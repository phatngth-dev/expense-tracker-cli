using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Expenses;

#region AddExpense
public static class AddExpense
{
    public sealed class Request
    {
        public string Description { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string? Category { get; set; }

        public DateOnly? Date { get; set; }
    }

    public sealed class Handler
    {
        private readonly IExpenseRepository _expenseRepository;
        private readonly ILogger<Handler> _logger;
        private readonly TimeProvider _timeProvider;

        public Handler(
            IExpenseRepository expenseRepository,
            ILogger<Handler> logger,
            TimeProvider timeProvider)
        {
            _expenseRepository = expenseRepository;
            _logger = logger;
            _timeProvider = timeProvider;
        }

        // ================================================
        // VALIDATION
        // ================================================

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
            return ExpenseValidation.ValidateDescription(request.Description)
                        .Then(_ => ExpenseValidation.ValidateAmount(request.Amount))
                        .Then(_ => ExpenseValidation.ValidateCategory(request.Category))
                        .Then(_ => ExpenseValidation.ValidateDate(request.Date));
        }

        // ================================================
        // HANDLE
        // ================================================

        public Task<ErrorOr<Expense>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            return ValidateRequest(request)
                .Then(_ => CreateExpense(request))
                .ThenAsync(expense =>
                    _expenseRepository.AddAsync(expense, cancellationToken))
                .ThenDo(expense =>
                    _logger.LogExpenseCreationSuccess(expense.Id, expense.Amount))
                .ElseDo(errors =>
                    _logger.LogExpenseCreationFailure(
                        string.Join(
                            "; ",
                            errors.Select(error => $"{error.Code}: {error.Description}"))));
        }

        // ================================================
        // CREATE EXPENSE ENTITY
        // ================================================

        private Expense CreateExpense(Request request)
        {
            var now = _timeProvider.GetUtcNow().UtcDateTime;
            var today = DateOnly.FromDateTime(
                _timeProvider.GetLocalNow().DateTime);

            return new Expense
            {
                Description = request.Description.Trim(),
                Amount = request.Amount,
                Category = ExpenseValidation.NormalizeCategory(request.Category),
                Date = request.Date ?? today,
                CreatedAt = now,
                UpdatedAt = now
            };
        }
    }
}
#endregion