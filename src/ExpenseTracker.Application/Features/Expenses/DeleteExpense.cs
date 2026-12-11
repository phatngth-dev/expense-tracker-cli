using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Expenses;

#region DeleteExpense
public static class DeleteExpense
{
    public sealed record Request(int ExpenseId);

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

        public Task<ErrorOr<Deleted>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            return ValidateRequest(request)
                .ThenAsync(_ =>
                    _expenseRepository.GetByIdAsync(
                        request.ExpenseId,
                        cancellationToken))
                .ThenAsync(async expense =>
                {
                    var deleteResult = await _expenseRepository.DeleteAsync(
                        expense.Id,
                        cancellationToken);

                    return deleteResult.Then(_ => Result.Deleted);
                })
                .ThenDo(_ =>
                    _logger.LogExpenseDeleteSuccess(request.ExpenseId))
                .ElseDo(errors =>
                    _logger.LogExpenseDeleteFailure(
                        request.ExpenseId,
                        string.Join(
                            "; ",
                            errors.Select(error => error.Description))));
        }

        private static ErrorOr<Success> ValidateRequest(Request request)
        {
            return request switch
            {
                null => RequestErrors.Required,
                { ExpenseId: <= 0 } => ExpenseErrors.Id.Invalid,
                _ => Result.Success
            };
        }
    }
}
#endregion