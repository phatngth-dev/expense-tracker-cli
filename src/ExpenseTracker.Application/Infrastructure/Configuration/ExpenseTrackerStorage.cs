using Microsoft.Extensions.Configuration;

namespace ExpenseTracker.Application.Infrastructure.Configuration;

#region ExpenseTrackerStorage
/// <summary>
/// Resolves the location of the JSON file used by
/// <see cref="Persistence.JsonExpenseRepository"/> from configuration.
/// Registered as <see cref="IExpenseTrackerStorage"/> in DI.
/// </summary>
public sealed class ExpenseTrackerStorage : IExpenseTrackerStorage
{
    public const string DataFileEnvironmentVariable = "EXPENSETRACKER_DATA_FILE";

    public const string DefaultDataFileName = "expenses.json";

    private readonly IConfiguration _configuration;

    public ExpenseTrackerStorage(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        _configuration = configuration;
    }

    public ErrorOr<string> GetDataFilePath() =>
        ResolveConfiguredPath().Then(NormalizePath);

    private ErrorOr<string> ResolveConfiguredPath()
    {
        return _configuration[DataFileEnvironmentVariable] switch
        {
            { } value when !string.IsNullOrWhiteSpace(value) => value.Trim(),
            _ => Path.Combine(
                Directory.GetCurrentDirectory(),
                DefaultDataFileName)
        };
    }

    private static ErrorOr<string> NormalizePath(string path)
    {
        try
        {
            // Normalise separators and make the path absolute for the current OS.
            return Path.GetFullPath(ExpandHomeDirectory(path));
        }
        catch (Exception exception)
            when (exception is ArgumentException or PathTooLongException or NotSupportedException)
        {
            return Persistence.StorageErrors.InvalidPath(exception.Message);
        }
    }

    /// <summary>
    /// Expands a leading <c>~</c> to the current user's profile directory.
    /// Both <c>~/</c> and <c>~\\</c> are accepted, and a mix of separators is
    /// handled, so configuration files stay portable between Unix-like
    /// systems and Windows.
    /// </summary>
    private static string ExpandHomeDirectory(string path)
    {
        var homeDirectory = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        return path switch
        {
            "~" => homeDirectory,
            _ when !HasHomeDirectoryPrefix(path) => path,
            _ when string.IsNullOrWhiteSpace(homeDirectory) => path,
            _ => CombineWithHomeDirectory(homeDirectory, path)
        };
    }

    private static bool HasHomeDirectoryPrefix(string path)
    {
        return path.Length >= 2 &&
            path[0] == '~' &&
            path[1] is '/' or '\\';
    }

    private static string CombineWithHomeDirectory(
        string homeDirectory,
        string path)
    {
        var segments = path[2..].Split(
            ['/', '\\'],
            StringSplitOptions.RemoveEmptyEntries);

        return segments.Length == 0
            ? homeDirectory
            : Path.Combine([homeDirectory, .. segments]);
    }
}
#endregion