using ErrorOr;

using ExpenseTracker.Application.Infrastructure.Configuration;
using ExpenseTracker.Application.Infrastructure.Persistence;

using ExpenseTracker.Integration.Tests.Fakes;

namespace ExpenseTracker.Integration.Tests.Fakes;

#region FixedExpenseTrackerStorage
/// <summary>Test double resolving to one fixed data-file path.</summary>
public sealed class FixedExpenseTrackerStorage(string filePath) : IExpenseTrackerStorage
{
    public ErrorOr<string> GetDataFilePath() =>
        string.IsNullOrWhiteSpace(filePath)
            ? StorageErrors.InvalidPath("The data file path cannot be empty.")
            : Path.GetFullPath(filePath);
}
#endregion