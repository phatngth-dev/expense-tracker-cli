namespace ExpenseTracker.Application.Infrastructure.Configuration;

#region IExpenseTrackerStorage
/// <summary>
/// Resolves the JSON data-file location. Registered in DI
/// (<see cref="ExpenseTrackerStorage"/>) and consumed by the JSON
/// repository instead of a static helper.
/// </summary>
public interface IExpenseTrackerStorage
{
    ErrorOr<string> GetDataFilePath();
}
#endregion