namespace ExpenseTracker.Application.Common.Messages;

#region OutputLabels
/// <summary>
/// Status labels and process exit codes shared by the CLI and the message
/// formatter. Keeping the mapping in one place guarantees that a message never
/// claims a different status than the process actually returns.
/// </summary>
public static class OutputLabels
{
    public const string Success = "[SUCCESS]";
    public const string Failure = "[ERROR]";
    public const string Usage = "[USAGE]";
    public const string Warning = "[WARNING]";

    public static class CliStatusCodes
    {
        public const int Success = 0;
        public const int Failure = 1;
        public const int Usage = 2;
    }

    public static string ForStatusCode(int statusCode)
    {
        return statusCode switch
        {
            CliStatusCodes.Success => Success,
            CliStatusCodes.Failure => Failure,
            CliStatusCodes.Usage => Usage,
            _ => Failure
        };
    }
}
#endregion