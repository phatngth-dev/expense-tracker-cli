using AwesomeAssertions;

using ExpenseTracker.Cli.Parsing;

using Xunit;

namespace ExpenseTracker.Cli.Tests.Parsing;

#region ExpenseOptionParser.Spec
public sealed class ExpenseOptionParserSpec
{
    [Theory]
    [InlineData("1", true, 1)]
    [InlineData("007", true, 7)]
    [InlineData("0", false, 0)]
    [InlineData("-1", false, 0)]
    [InlineData("abc", false, 0)]
    [InlineData(null, false, 0)]
    public void TryParseId_ParsesOnlyPositiveIntegers(
        string? value,
        bool expectedSuccess,
        int expectedId)
    {
        var success = ExpenseOptionParser.TryParseId(value, out var id);

        success.Should().Be(expectedSuccess);
        id.Should().Be(expectedId);
    }

    [Theory]
    [InlineData("20", true)]
    [InlineData("20.50", true)]
    [InlineData("-5", true)]
    [InlineData("abc", false)]
    [InlineData(null, false)]
    public void TryParseAmount_ParsesInvariantDecimals(
        string? value,
        bool expectedSuccess)
    {
        ExpenseOptionParser.TryParseAmount(value, out var amount)
            .Should().Be(expectedSuccess);
    }

    [Theory]
    [InlineData("1", true, 1)]
    [InlineData("12", true, 12)]
    [InlineData("13", true, 13)]
    [InlineData("abc", false, 0)]
    [InlineData(null, false, 0)]
    public void TryParseMonth_ParsesIntegers(
        string? value,
        bool expectedSuccess,
        int expectedMonth)
    {
        var success = ExpenseOptionParser.TryParseMonth(value, out var month);

        success.Should().Be(expectedSuccess);
        month.Should().Be(expectedMonth);
    }

    [Theory]
    [InlineData("2026", true, 2026)]
    [InlineData("0", true, 0)]
    [InlineData("abc", false, 0)]
    [InlineData(null, false, 0)]
    public void TryParseYear_ParsesIntegers(
        string? value,
        bool expectedSuccess,
        int expectedYear)
    {
        var success = ExpenseOptionParser.TryParseYear(value, out var year);

        success.Should().Be(expectedSuccess);
        year.Should().Be(expectedYear);
    }

    [Theory]
    [InlineData("2026-08-06", true)]
    [InlineData("06/08/2026", false)]
    [InlineData("2026-13-01", false)]
    [InlineData(null, false)]
    public void TryParseDate_AcceptsOnlyIsoDates(
        string? value,
        bool expectedSuccess)
    {
        ExpenseOptionParser.TryParseDate(value, out _)
            .Should().Be(expectedSuccess);
    }
}
#endregion