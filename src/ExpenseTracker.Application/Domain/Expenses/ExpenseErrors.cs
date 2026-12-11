using ExpenseTracker.Application.Domain.Expenses;

namespace ExpenseTracker.Application.Domain.Expenses;

#region ExpenseErrors
/// <summary>
/// Validation errors owned by the expense resource.
/// </summary>
public static class ExpenseErrors
{
    public static class Id
    {
        public static Error Invalid => Error.Validation(
            code: "expense.id.invalid",
            description: "The expense ID must be a positive integer.");
    }

    public static class Description
    {
        public static class Required
        {
            public static Error Error => Error.Validation(
                code: "expense.description.empty",
                description: "The description cannot be empty.");
        }

        public static class Length
        {
            public static Error Error => Error.Validation(
                code: "expense.description.length",
                description: $"The description must be between {ExpenseConstraints.Description.Min} and {ExpenseConstraints.Description.Max} characters.");
        }
    }

    public static class Amount
    {
        public static class Required
        {
            public static Error Error => Error.Validation(
                code: "expense.amount.empty",
                description: "The amount cannot be empty.");
        }

        public static class Positive
        {
            public static Error Error => Error.Validation(
                code: "expense.amount.positive",
                description: "The amount must be greater than zero.");
        }

        public static class Precision
        {
            public static Error Error => Error.Validation(
                code: "expense.amount.precision",
                description: $"The amount cannot have more than {ExpenseConstraints.Amount.DecimalPlaces} decimal places.");
        }

        public static class MaximumExceeded
        {
            public static Error Error => Error.Validation(
                code: "expense.amount.maximum",
                description: $"The amount cannot exceed {ExpenseConstraints.Amount.Maximum}.");
        }
    }

    public static class Category
    {
        public static class Length
        {
            public static Error Error => Error.Validation(
                code: "expense.category.length",
                description: $"The category cannot exceed {ExpenseConstraints.Category.Max} characters.");
        }
    }

    public static class Date
    {
        public static class Required
        {
            public static Error Error => Error.Validation(
                code: "expense.date.empty",
                description: "The expense date cannot be empty.");
        }
    }

    public static class Update
    {
        public static Error NoFields => Error.Validation(
            code: "expense.update.empty",
            description: "Provide at least one field to update.");
    }

    public static class Filter
    {
        public static class InRange
        {
            public static Error Error => Error.Validation(
                code: "expense.filter.invalid",
                description: "The specified expense filter is invalid.");
        }
    }
    public static class Repository
    {
        public static Error ExpenseRequired => Error.Validation(
            code: "expense.required",
            description: "Expense cannot be null.");

        public static Error DescriptionRequired => Error.Validation(
            code: "expense.description.empty",
            description: "Expense description cannot be empty.");

        public static Error IdRequired => Error.Validation(
            code: "expense.id.empty",
            description: "Expense ID cannot be empty.");

        public static Error AmountInvalid => Error.Validation(
            code: "expense.amount.invalid",
            description: "Expense amount must be greater than zero.");

        public static Error NotFound(int id) => Error.NotFound(
            code: "expense.not-found",
            description: $"Expense with ID '{id}' was not found.");

        public static Error DuplicateId(int id) => Error.Conflict(
            code: "expense.duplicate-id",
            description: $"Expense with ID '{id}' already exists.");
    }

}
#endregion