using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Common.Errors;
using ExpenseTracker.Application.Common.Messages;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Domain.Common;

#region CalendarErrors.Spec
public sealed class CalendarErrorsSpec
{
    public static TheoryData<Error, string> ValidationErrors => new()
    {
        { CalendarErrors.Month.InRange.Error, "expense.month.invalid" },
        { CalendarErrors.Year.InRange.Error, "expense.year.invalid" },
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
}
#endregion