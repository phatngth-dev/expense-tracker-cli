namespace ExpenseTracker.Cli.Messages;

#region CliMessages
/// <summary>
/// CLI-only prompts and storage output. Business messages stay in the
/// application layer so the command surface can evolve independently.
/// </summary>
public static class CliMessages
{
    public const string InvalidExpenseId =
        "Invalid expense ID '{0}'. An expense ID must be a positive integer.";

    public const string DescriptionRequired =
        "--description is required.";

    public const string AmountRequired =
        "--amount is required.";

    public const string MonthRequired =
        "--month is required.";

    public const string InvalidAmount =
        "Invalid amount '{0}'. The amount must be a positive number with at most two decimal places.";

    public const string InvalidMonth =
        "Invalid month '{0}'. The month must be between 1 and 12.";

    public const string InvalidYear =
        "Invalid year '{0}'. The year must be between 1 and 9999.";

    public const string InvalidDate =
        "Invalid date '{0}'. Use the format yyyy-MM-dd.";

    public const string UpdateRequiresField =
        "Provide at least one of --description, --amount, --category or --date.";

    public const string StorageFile =
        "Storage file: {0}";

    public const string StorageDirectory =
        "  Directory: {0}";

    public const string StorageFileName =
        "  File name: {0}";

    public const string StorageExists =
        "  Exists: {0}";

    public const string StorageSize =
        "  Size: {0} bytes";

    public const string StorageLastModified =
        "  Last modified (UTC): {0}";

    public const string StorageNotCreated =
        "  The storage file has not been created yet.";

    public const string StorageInitialized =
        "Storage file created at {0}.";

    public const string StorageAlreadyExists =
        "Storage file already exists at {0}.";

    public const string Yes = "yes";

    public const string No = "no";
}
#endregion