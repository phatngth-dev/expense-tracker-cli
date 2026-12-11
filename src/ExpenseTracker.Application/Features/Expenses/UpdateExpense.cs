using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Expenses;

#region UpdateExpense
public static class UpdateExpense
{
    public sealed record Request(
        int ExpenseId,
        string? Description,
        decimal? Amount,
        string? Category,
        DateOnly? Date);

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

        public Task<ErrorOr<Expense>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            return ValidateRequest(request)
                .ThenAsync(_ =>
                    _expenseRepository.GetByIdAsync(
                        request.ExpenseId,
                        cancellationToken))
                .Then(expense => ApplyChanges(expense, request))
                .ThenAsync(async expense =>
                {
                    var updateResult = await _expenseRepository.UpdateAsync(
                        expense,
                        cancellationToken);

                    return updateResult.Then(_ => expense);
                })
                .ThenDo(expense =>
                    _logger.LogExpenseUpdateSuccess(expense.Id))
                .ElseDo(errors =>
                    _logger.LogExpenseUpdateFailure(
                        request?.ExpenseId ?? 0,
                        string.Join(
                            "; ",
                            errors.Select(error => error.Description))));
        }

        // ================================================
        // VALIDATION
        // ================================================

        public static ErrorOr<Success> ValidateRequest(Request request)
        {
            return request switch
            {
                null => RequestErrors.Required,
                { ExpenseId: <= 0 } => ExpenseErrors.Id.Invalid,
                { Description: null, Amount: null, Category: null, Date: null } =>
                    ExpenseErrors.Update.NoFields,
                _ => ValidateFields(request)
            };
        }

        private static ErrorOr<Success> ValidateFields(Request request)
        {
            return ValidateDescriptionIfPresent(request.Description)
                .Then(_ => ValidateAmountIfPresent(request.Amount))
                .Then(_ => ExpenseValidation.ValidateCategory(request.Category))
                .Then(_ => ExpenseValidation.ValidateDate(request.Date));
        }

        private static ErrorOr<Success> ValidateDescriptionIfPresent(string? description)
        {
            return description switch
            {
                null => Result.Success,
                _ => ExpenseValidation.ValidateDescription(description)
            };
        }

        private static ErrorOr<Success> ValidateAmountIfPresent(decimal? amount)
        {
            return amount switch
            {
                null => Result.Success,
                { } value => ExpenseValidation.ValidateAmount(value)
            };
        }

        // ================================================
        // APPLY CHANGES
        // ================================================

        private Expense ApplyChanges(
            Expense expense,
            Request request)
        {
            return expense with
            {
                Description = request.Description?.Trim() ?? expense.Description,
                Amount = request.Amount ?? expense.Amount,
                Category = request.Category switch
                {
                    null => expense.Category,
                    _ => ExpenseValidation.NormalizeCategory(request.Category)
                },
                Date = request.Date ?? expense.Date,
                UpdatedAt = _timeProvider.GetUtcNow().UtcDateTime
            };
        }
    }
}
#endregion