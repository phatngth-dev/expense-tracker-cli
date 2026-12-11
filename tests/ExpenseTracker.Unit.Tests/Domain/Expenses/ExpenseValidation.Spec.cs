using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Domain.Expenses;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Domain.Expenses;

#region ExpenseValidation.Spec
public sealed class ExpenseValidationSpec
{
    public static TheoryData<string?, string?> DescriptionCases => new()
    {
        { "Lunch", null },
        { "  Lunch  ", null },
        { "", "expense.description.empty" },
        { "   ", "expense.description.empty" },
        { null, "expense.description.empty" },
        {
            new string('d', ExpenseConstraints.Description.Max + 1),
            "expense.description.length"
        }
    };

    public static TheoryData<decimal, string?> AmountCases => new()
    {
        { 20m, null },
        { 20.50m, null },
        { 1_000_000_000m, null },
        { 0m, "expense.amount.positive" },
        { -1m, "expense.amount.positive" },
        { 1_000_000_001m, "expense.amount.maximum" },
        { 20.005m, "expense.amount.precision" }
    };

    [Theory]
    [MemberData(nameof(DescriptionCases))]
    public void ValidateDescription_ReturnsExpectedResult(
        string? description,
        string? expectedErrorCode)
    {
        var result = ExpenseValidation.ValidateDescription(description);

        AssertResult(result, expectedErrorCode);
    }

    [Theory]
    [MemberData(nameof(AmountCases))]
    public void ValidateAmount_ReturnsExpectedResult(
        decimal amount,
        string? expectedErrorCode)
    {
        var result = ExpenseValidation.ValidateAmount(amount);

        AssertResult(result, expectedErrorCode);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("Food", null)]
    [InlineData("  Food  ", null)]
    public void ValidateCategory_WithAllowedValue_Succeeds(
        string? category,
        string? _)
    {
        var result = ExpenseValidation.ValidateCategory(category);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateCategory_WithTooLongValue_ReturnsLengthError()
    {
        var category = new string('c', ExpenseConstraints.Category.Max + 1);

        var result = ExpenseValidation.ValidateCategory(category);

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.category.length");
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("2026-08-06", null)]
    public void ValidateDate_WithValidDate_Succeeds(
        string? dateValue,
        string? _)
    {
        DateOnly? date = dateValue is null ? null : DateOnly.Parse(dateValue);

        var result = ExpenseValidation.ValidateDate(date);

        result.IsError.Should().BeFalse();
    }

    [Fact]
    public void ValidateDate_WithDefaultDate_ReturnsRequiredError()
    {
        var result = ExpenseValidation.ValidateDate(default(DateOnly));

        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be("expense.date.empty");
    }

    [Theory]
    [InlineData(null, ExpenseConstraints.DefaultCategory)]
    [InlineData("", ExpenseConstraints.DefaultCategory)]
    [InlineData("   ", ExpenseConstraints.DefaultCategory)]
    [InlineData("  Food  ", "Food")]
    public void NormalizeCategory_ReturnsTrimmedOrDefaultValue(
        string? category,
        string expected)
    {
        ExpenseValidation.NormalizeCategory(category).Should().Be(expected);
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