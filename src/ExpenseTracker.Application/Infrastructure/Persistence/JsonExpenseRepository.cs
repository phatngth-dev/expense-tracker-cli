using System.Text.Json;
using System.Text.Json.Serialization;

using ExpenseTracker.Application.Infrastructure.Configuration;

namespace ExpenseTracker.Application.Infrastructure.Persistence;

#region JsonExpenseRepository
public sealed partial class JsonExpenseRepository : IExpenseTrackerRepository
{
    public string FilePath { get; }

    private readonly SemaphoreSlim _semaphore = new(1, 1);

    // Null means the JSON file has not been loaded yet.
    private ExpenseStoreDocument? _cache;

    public JsonExpenseRepository(IExpenseTrackerStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);

        FilePath = storage.GetDataFilePath() switch
        {
            { IsError: true } result => throw new InvalidOperationException(
                result.FirstError.Description),
            var result => result.Value
        };
    }

}
#endregion