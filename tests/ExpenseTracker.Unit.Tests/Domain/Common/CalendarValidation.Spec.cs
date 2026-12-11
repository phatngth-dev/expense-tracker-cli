using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Domain.Common;

#region CalendarValidation.Spec
[Trait("Category", "Validation")]
[Trait("Layer", "Application")]
public sealed class CalendarValidationSpec
{
    public sealed class MonthValidationCases : TheoryData<int?, string?>
    {
        public MonthValidationCases()
        {
            Add(null, null);
            Add(1, null);
            Add(12, null);
            Add(0, "expense.month.invalid");
            Add(13, "expense.month.invalid");
        }
    }

    public static TheoryData<int?, string?> MonthCases => new()
    {
        { null, null },
        { 1, null },
        { 12, null },
        { 0, "expense.month.invalid" },
        { 13, "expense.month.invalid" }
    };

    public static TheoryData<int?, string?> YearCases => new()
    {
        { null, null },
        { 1, null },
        { 9999, null },
        { 0, "expense.year.invalid" },
        { 10000, "expense.year.invalid" }
    };

    [Theory]
    [MemberData(nameof(MonthCases))]
    public void ValidateMonth_ReturnsExpectedResult(
        int? month,
        string? expectedErrorCode)
    {
        var result = CalendarValidation.ValidateMonth(month);

        AssertResult(result, expectedErrorCode);
    }

    [Theory]
    [MemberData(nameof(YearCases))]
    public void ValidateYear_ReturnsExpectedResult(
        int? year,
        string? expectedErrorCode)
    {
        var result = CalendarValidation.ValidateYear(year);

        AssertResult(result, expectedErrorCode);
    }

    [Theory]
    [ClassData(typeof(MonthValidationCases))]
    public void ValidateMonth_WithClassData_ReturnsExpectedResult(
        int? month,
        string? expectedErrorCode)
    {
        var result = CalendarValidation.ValidateMonth(month);

        if (expectedErrorCode is null)
        {
            result.IsError.Should().BeFalse();
            return;
        }

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(expectedErrorCode);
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