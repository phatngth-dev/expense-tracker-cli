namespace ExpenseTracker.Cli.Messages;

#region UsageText
/// <summary>
/// The usage banner shown by <c>help</c>, <c>--help</c> and bare invocation.
/// </summary>
public static class UsageText
{
    public const string Value =
        """
        Usage:
          expense-cli add --description <text> --amount <amount> [--category <name>] [--date <yyyy-MM-dd>]
          expense-cli list [--month <1-12>] [--year <yyyy>] [--category <name>]
          expense-cli update --id <id> [--description <text>] [--amount <amount>] [--category <name>] [--date <yyyy-MM-dd>]
          expense-cli delete --id <id>
          expense-cli summary [--month <1-12>] [--year <yyyy>]
          expense-cli export [--output <path>] [--month <1-12>] [--year <yyyy>] [--category <name>]
          expense-cli budget set --month <1-12> [--year <yyyy>] --amount <amount>
          expense-cli budget list [--year <yyyy>]
          expense-cli budget remove --month <1-12> [--year <yyyy>]
          expense-cli storage [info]
          expense-cli storage path
          expense-cli storage init
          expense-cli help

        Options:
          -h, --help       Show help and usage information.
          --version        Show version information.

        Environment:
          EXPENSETRACKER_DATA_FILE   Path to the JSON data file. Defaults to expenses.json
                                     in the current working directory. Relative paths and
                                     a leading ~ are resolved by the current OS.
        """;
}
#endregion