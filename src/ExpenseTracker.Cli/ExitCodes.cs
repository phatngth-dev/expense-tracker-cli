using ExpenseTracker.Application.Common.Messages;

namespace ExpenseTracker.Cli;

#region ExitCodes
/// <summary>
/// Process exit codes used by the CLI. Values are shared with
/// <see cref="OutputLabels"/> so message labels always match.
/// </summary>
public static class ExitCodes
{
    /// <summary>The command completed successfully.</summary>
    public const int Success = OutputLabels.CliStatusCodes.Success;

    /// <summary>Validation, not-found, conflict or storage failure.</summary>
    public const int Failure = OutputLabels.CliStatusCodes.Failure;

    /// <summary>Invalid usage, such as a malformed amount or expense ID.</summary>
    public const int Usage = OutputLabels.CliStatusCodes.Usage;
}
#endregion