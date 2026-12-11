using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Domain.Budgets;

#region BudgetValidation.Spec
public sealed class BudgetValidationSpec
{
    public static TheoryData<decimal, string?> BudgetAmountCases => new()
    {
        { 500m, null },
        { 500.25m, null },
        { 1_000_000_000m, null },
        { 0m, "budget.amount.positive" },
        { -1m, "budget.amount.positive" },
        { 1_000_000_001m, "budget.amount.maximum" },
        { 10.005m, "budget.amount.precision" }
    };

    [Theory]
    [MemberData(nameof(BudgetAmountCases))]
    public void ValidateBudgetAmount_ReturnsExpectedResult(
        decimal amount,
        string? expectedErrorCode)
    {
        var result = BudgetValidation.ValidateAmount(amount);

        AssertResult(result, expectedErrorCode);
    }

    private static void AssertResult(
        ErrorOr<Success> result,
        string? expectedErrorCode)
    {
        if (expectedErrorCode is null)
        {
            result.IsError.Should().BeFalse();
            return;
        }

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedErrorCode);
    }
}
#endregion