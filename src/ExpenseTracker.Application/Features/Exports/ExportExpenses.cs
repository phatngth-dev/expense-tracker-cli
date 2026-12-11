using System.Globalization;
using System.Text;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Features.Exports;

#region ExportExpenses
public static class ExportExpenses
{
    public sealed record Request(ExpenseFilter Filter);

    public sealed record Result(string Content, int Count);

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

        public Task<ErrorOr<Result>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            return ValidateRequest(request)
                .ThenAsync(_ => _expenseRepository.GetAllAsync(
                    request.Filter,
                    cancellationToken))
                .Then(BuildResult)
                .ThenDo(result => _logger.LogExpenseExportSuccess(result.Count))
                .ElseDo(errors => LogFailure(errors));
        }

        private static Result BuildResult(List<Expense> expenses)
        {
            var builder = new StringBuilder();

            builder.AppendLine("Id,Date,Description,Amount,Category");

            foreach (var expense in expenses)
            {
                builder.Append(expense.Id.ToString(CultureInfo.InvariantCulture));
                builder.Append(',');
                builder.Append(expense.Date.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture));
                builder.Append(',');
                builder.Append(Escape(expense.Description));
                builder.Append(',');
                builder.Append(expense.Amount.ToString(
                    "0.00",
                    CultureInfo.InvariantCulture));
                builder.Append(',');
                builder.Append(Escape(expense.Category));
                builder.AppendLine();
            }

            return new Result(builder.ToString(), expenses.Count);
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

        private static string Escape(string value)
        {
            return value switch
            {
                _ when !value.Contains(',', StringComparison.Ordinal) &&
                    !value.Contains('"', StringComparison.Ordinal) &&
                    !value.Contains('\r', StringComparison.Ordinal) &&
                    !value.Contains('\n', StringComparison.Ordinal) => value,

                _ => string.Concat(
                    "\"",
                    value.Replace("\"", "\"\"", StringComparison.Ordinal),
                    "\"")
            };
        }

        private void LogFailure(IEnumerable<Error> errors)
        {
            _logger.LogExpenseExportFailure(
                string.Join(
                    "; ",
                    errors.Select(error => error.Description)));
        }
    }
}
#endregion