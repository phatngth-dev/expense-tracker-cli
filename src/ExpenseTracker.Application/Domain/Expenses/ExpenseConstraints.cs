namespace ExpenseTracker.Application.Domain.Expenses;

#region ExpenseConstraints
/// <summary>
/// Immutable business limits shared by validation, persistence and the CLI.
/// Keeping them in the domain project stops presentation concerns from
/// becoming the source of truth.
/// </summary>
public static class ExpenseConstraints
{
    public const string DefaultCategory = "general";

    public static class Description
    {
        public const int Min = 1;
        public const int Max = 120;
    }

    public static class Amount
    {
        public const decimal Maximum = 1_000_000_000m;
        public const int DecimalPlaces = 2;
    }

    public static class Category
    {
        public const int Max = 50;
    }

    public static class Month
    {
        public const int Min = 1;
        public const int Max = 12;
    }

    public static class Year
    {
        public const int Min = 1;
        public const int Max = 9999;
    }
}
#endregion