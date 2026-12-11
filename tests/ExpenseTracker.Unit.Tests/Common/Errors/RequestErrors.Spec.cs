using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Common.Errors;
using ExpenseTracker.Application.Common.Messages;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Common.Errors;

#region RequestErrors.Spec
public sealed class RequestErrorsSpec
{
    public static TheoryData<Error, string> ValidationErrors => new()
    {
        { RequestErrors.Required, "request.required" },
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