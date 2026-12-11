using System.Text.Json;
using System.Text.Json.Serialization;

namespace ExpenseTracker.Application.Infrastructure.Persistence;

#region JsonExpenseRepository.Persistence
public sealed partial class JsonExpenseRepository
{
    private static readonly JsonSerializerOptions SerializerOptions =
        CreateSerializerOptions();

    private Task<ErrorOr<Success>> EnsureLoadedAsync(
        CancellationToken cancellationToken) =>
        _cache switch
        {
            not null => Task.FromResult<ErrorOr<Success>>(Result.Success),
            _ => LoadDocumentAsync(cancellationToken)
        };

    private async Task<ErrorOr<Success>> LoadDocumentAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            EnsureDirectory();

            return File.Exists(FilePath)
                ? await ReadCacheAsync(cancellationToken)
                : CacheEmptyDocument();
        }
        catch (JsonException exception)
        {
            _cache = null;
            return StorageErrors.CorruptDocument(exception.Message);
        }
        catch (Exception exception)
            when (exception is IOException or UnauthorizedAccessException)
        {
            _cache = null;
            return StorageErrors.ReadFailed(exception.Message);
        }
    }

    private void EnsureDirectory()
    {
        switch (Path.GetDirectoryName(FilePath))
        {
            case null or "":
                break;
            case { } directory:
                Directory.CreateDirectory(directory);
                break;
        }
    }

    private ErrorOr<Success> CacheEmptyDocument()
    {
        _cache = new ExpenseStoreDocument();
        return Result.Success;
    }

    private async Task<ErrorOr<Success>> ReadCacheAsync(
        CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync(FilePath, cancellationToken);

        return json switch
        {
            _ when string.IsNullOrWhiteSpace(json) => CacheEmptyDocument(),
            _ => ParseCache(json)
        };
    }

    private ErrorOr<Success> ParseCache(string json)
    {
        // Backwards compatibility: older versions stored a bare expense array.
        _cache = json.TrimStart().StartsWith('[')
            ? new ExpenseStoreDocument
            {
                Expenses = JsonSerializer.Deserialize<List<Expense>>(
                    json,
                    SerializerOptions) ?? [],
                Budgets = []
            }
            : JsonSerializer.Deserialize<ExpenseStoreDocument>(
                json,
                SerializerOptions) ?? new ExpenseStoreDocument();

        return NormalizeAndValidate(_cache)
            .ElseDo(_ => _cache = null);
    }

    private static ErrorOr<Success> NormalizeAndValidate(ExpenseStoreDocument document)
    {
        document.Expenses ??= [];
        document.Budgets ??= [];

        var validationError = document switch
        {
            _ when document.Expenses.Any(expense => expense is null) =>
                StorageErrors.Expense.Null,
            _ when document.Expenses.Any(expense => expense.Id <= 0) =>
                StorageErrors.Expense.InvalidId,
            _ when document.Expenses.Any(
                expense => string.IsNullOrWhiteSpace(expense.Description)) =>
                StorageErrors.Expense.EmptyDescription,
            _ when document.Expenses.Any(expense => expense.Amount <= 0) =>
                StorageErrors.Expense.InvalidAmount,
            _ when document.Expenses
                .GroupBy(expense => expense.Id)
                .Any(group => group.Count() > 1) =>
                StorageErrors.Expense.DuplicateIds,
            _ when document.Budgets.Any(budget => budget is null) =>
                StorageErrors.Budget.Null,
            _ when document.Budgets.Any(budget =>
                budget.Year < ExpenseConstraints.Year.Min ||
                budget.Year > ExpenseConstraints.Year.Max ||
                budget.Month < ExpenseConstraints.Month.Min ||
                budget.Month > ExpenseConstraints.Month.Max ||
                budget.Amount <= 0) =>
                StorageErrors.Budget.Invalid,
            _ when document.Budgets
                .GroupBy(budget => (budget.Year, budget.Month))
                .Any(group => group.Count() > 1) =>
                StorageErrors.Budget.Duplicate,
            _ => (Error?)null
        };

        if (validationError is not null)
        {
            return validationError.Value;
        }

        var maximumId = document.Expenses.Count == 0
            ? 0
            : document.Expenses.Max(expense => expense.Id);

        document.NextExpenseId = Math.Max(
            document.NextExpenseId,
            maximumId + 1);

        return Result.Success;
    }

    private async Task<ErrorOr<Success>> SaveAsync(
        ExpenseStoreDocument document,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(FilePath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var tempPath = FilePath + ".tmp";

        try
        {
            await using (var stream = new FileStream(
                tempPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                useAsync: true))
            {
                await JsonSerializer.SerializeAsync(
                    stream,
                    document,
                    SerializerOptions,
                    cancellationToken);

                await stream.FlushAsync(cancellationToken);
            }

            // Replace the original file after successful serialization.
            File.Move(tempPath, FilePath, overwrite: true);

            // Update memory only after persistence succeeds.
            _cache = document;

            return Result.Success;
        }
        catch (Exception exception)
            when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return StorageErrors.WriteFailed(exception.Message);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    private static ExpenseStoreDocument CopyDocument(ExpenseStoreDocument document)
    {
        // Shallow list copy only: entities are immutable, so sharing their
        // references between the cache and a pending write is safe.
        return new ExpenseStoreDocument
        {
            Version = document.Version,
            NextExpenseId = document.NextExpenseId,
            Expenses = [.. document.Expenses],
            Budgets = [.. document.Budgets]
        };
    }

    private async Task<ErrorOr<T>> WithLoadedDocumentAsync<T>(
        Func<ExpenseStoreDocument, CancellationToken, Task<ErrorOr<T>>> operation,
        CancellationToken cancellationToken)
    {
        await _semaphore.WaitAsync(cancellationToken);

        try
        {
            return await EnsureLoadedAsync(cancellationToken)
                .ThenAsync(_ => operation(_cache!, cancellationToken));
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static JsonSerializerOptions CreateSerializerOptions()
    {
        return new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition =
                JsonIgnoreCondition.WhenWritingNull
        };
    }
}
#endregion