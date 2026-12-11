using AwesomeAssertions;

using ErrorOr;

using ExpenseTracker.Application.Common.Errors;
using ExpenseTracker.Application.Common.Messages;

using Xunit;
namespace ExpenseTracker.Unit.Tests.Common.Messages;

#region OutputLabels.Spec
public sealed class OutputLabelsSpec
{
    [Theory]
    [InlineData(0, "[SUCCESS]")]
    [InlineData(1, "[ERROR]")]
    [InlineData(2, "[USAGE]")]
    [InlineData(99, "[ERROR]")]
    public void ForStatusCode_MapsKnownAndUnknownCodes(
        int statusCode,
        string expectedLabel)
    {
        OutputLabels.ForStatusCode(statusCode).Should().Be(expectedLabel);
    }
}
#endregion