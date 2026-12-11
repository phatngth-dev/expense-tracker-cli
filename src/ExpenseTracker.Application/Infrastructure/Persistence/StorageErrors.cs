using ExpenseTracker.Application.Domain.Budgets;
using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Application.Infrastructure.Persistence;

#region StorageErrors
/// <summary>
/// Failures raised when a persisted JSON document cannot be trusted. Like the
/// domain resource errors, each failure carries a stable ErrorOr code and a
/// description built from the matching domain constraints.
/// </summary>
public static class StorageErrors
{
    public static class Expense
    {
        public static Error Null => Error.Failure(
            code: "storage.expense.null",
            description: "The JSON file contains a null expense.");

        public static Error InvalidId => Error.Failure(
            code: "storage.expense.id",
            description: "The JSON file contains an expense with an invalid ID.");

        public static Error DuplicateIds => Error.Failure(
            code: "storage.expense.duplicate-id",
            description: "The JSON file contains duplicate expense IDs.");

        public static Error InvalidAmount => Error.Failure(
            code: "storage.expense.amount",
            description: $"The JSON file contains an expense with an invalid amount. Amounts must be greater than zero and at most {ExpenseConstraints.Amount.Maximum}.");

        public static Error EmptyDescription => Error.Failure(
            code: "storage.expense.description",
            description: $"The JSON file contains an expense with an empty description. Descriptions must be between {ExpenseConstraints.Description.Min} and {ExpenseConstraints.Description.Max} characters.");
    }

    public static class Budget
    {
        public static Error Null => Error.Failure(
            code: "storage.budget.null",
            description: "The JSON file contains a null budget.");

        public static Error Invalid => Error.Failure(
            code: "storage.budget.invalid",
            description: $"The JSON file contains an invalid budget. Months must be between {ExpenseConstraints.Month.Min} and {ExpenseConstraints.Month.Max}, years between {ExpenseConstraints.Year.Min} and {ExpenseConstraints.Year.Max}, and amounts greater than zero and at most {BudgetConstraints.Amount.Maximum}.");

        public static Error Duplicate => Error.Failure(
            code: "storage.budget.duplicate",
            description: "The JSON file contains duplicate budgets for the same month.");
    }
    public static Error WriteFailed(string message) => Error.Failure(
        code: "storage.write.failed",
        description: message);

    public static Error CorruptDocument(string message) => Error.Failure(
        code: "storage.document.corrupt",
        description: message);

    public static Error ReadFailed(string message) => Error.Failure(
        code: "storage.read.failed",
        description: message);

    public static Error InvalidPath(string message) => Error.Failure(
        code: "storage.path.invalid",
        description: message);

}
#endregion