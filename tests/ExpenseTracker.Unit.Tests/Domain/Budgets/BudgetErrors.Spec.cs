using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Common.Errors;
using ExpenseTracker.Application.Common.Messages;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Domain.Budgets;

#region BudgetErrors.Spec
public sealed class BudgetErrorsSpec
{
    public static TheoryData<Error, string> ValidationErrors => new()
    {
        { BudgetErrors.Amount.Positive.Error, "budget.amount.positive" },
        { BudgetErrors.Amount.Precision.Error, "budget.amount.precision" },
        { BudgetErrors.Amount.MaximumExceeded.Error, "budget.amount.maximum" },
        { BudgetErrors.Repository.BudgetRequired, "budget.required" },
    };

    public static TheoryData<Error, ErrorType, string, string> RepositoryErrorCases => new()
    {
        { BudgetErrors.Repository.BudgetNotFound(2026, 8), ErrorType.NotFound, "budget.not-found", "08/2026" }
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