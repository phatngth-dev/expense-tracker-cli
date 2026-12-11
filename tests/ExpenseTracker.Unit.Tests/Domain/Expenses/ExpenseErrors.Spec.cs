using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Common.Errors;
using ExpenseTracker.Application.Common.Messages;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Domain.Expenses;

#region ExpenseErrors.Spec
public sealed class ExpenseErrorsSpec
{
    public static TheoryData<Error, string> ValidationErrors => new()
    {
        { ExpenseErrors.Id.Invalid, "expense.id.invalid" },
        { ExpenseErrors.Description.Required.Error, "expense.description.empty" },
        { ExpenseErrors.Description.Length.Error, "expense.description.length" },
        { ExpenseErrors.Amount.Required.Error, "expense.amount.empty" },
        { ExpenseErrors.Amount.Positive.Error, "expense.amount.positive" },
        { ExpenseErrors.Amount.Precision.Error, "expense.amount.precision" },
        { ExpenseErrors.Amount.MaximumExceeded.Error, "expense.amount.maximum" },
        { ExpenseErrors.Category.Length.Error, "expense.category.length" },
        { ExpenseErrors.Date.Required.Error, "expense.date.empty" },
        { ExpenseErrors.Filter.InRange.Error, "expense.filter.invalid" },
        { ExpenseErrors.Repository.ExpenseRequired, "expense.required" },
        { ExpenseErrors.Repository.DescriptionRequired, "expense.description.empty" },
        { ExpenseErrors.Repository.IdRequired, "expense.id.empty" },
        { ExpenseErrors.Repository.AmountInvalid, "expense.amount.invalid" },
    };

    public static TheoryData<Error, ErrorType, string, string> RepositoryErrorCases => new()
    {
        { ExpenseErrors.Repository.NotFound(7), ErrorType.NotFound, "expense.not-found", "ID '7'" },
        { ExpenseErrors.Repository.DuplicateId(7), ErrorType.Conflict, "expense.duplicate-id", "ID '7'" },
    };

    [Theory]
    [MemberData(nameof(ValidationErrors))]
    public void ValidationError_HasStableCodeAndDescription(
        Error error,
        string expectedCode)
    {
        error.Type.Should().Be(ErrorType.Validation);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().NotBeNullOrWhiteSpace();
    }

    [Theory]
    [MemberData(nameof(RepositoryErrorCases))]
    public void RepositoryError_HasExpectedTypeAndDescription(
        Error error,
        ErrorType expectedType,
        string expectedCode,
        string descriptionFragment)
    {
        error.Type.Should().Be(expectedType);
        error.Code.Should().Be(expectedCode);
        error.Description.Should().Contain(descriptionFragment);
    }
}
#endregion