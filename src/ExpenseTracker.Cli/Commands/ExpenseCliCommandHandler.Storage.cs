using System.Globalization;
using System.Text;

using ErrorOr;

using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Common.Messages;
using ExpenseTracker.Application.Domain.Expenses;
using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Application.Features.Exports;
using ExpenseTracker.Cli.Formatting;
using ExpenseTracker.Cli.Messages;
using ExpenseTracker.Cli.Parsing;

namespace ExpenseTracker.Cli.Commands;

#region ExpenseCliCommandHandler.Storage
public sealed partial class ExpenseCliCommandHandler
{
    public int ShowStorageInfo(TextWriter output)
    {
        var path = _expenseRepository.FilePath;
        var exists = File.Exists(path);
        var directory = Path.GetDirectoryName(path) ?? string.Empty;
        var fileName = Path.GetFileName(path);

        output.WriteLine(MessageFormatter.Format(
            ExitCodes.Success,
            CliMessages.StorageFile,
            path));

        WriteDetail(
            output,
            CliMessages.StorageDirectory,
            directory);

        WriteDetail(
            output,
            CliMessages.StorageFileName,
            fileName);

        WriteDetail(
            output,
            CliMessages.StorageExists,
            exists
                ? CliMessages.Yes
                : CliMessages.No);

        if (!exists)
        {
            output.WriteLine(
                CliMessages.StorageNotCreated);

            return ExitCodes.Success;
        }

        var fileInfo = new FileInfo(path);

        WriteDetail(
            output,
            CliMessages.StorageSize,
            fileInfo.Length);

        WriteDetail(
            output,
            CliMessages.StorageLastModified,
            fileInfo.LastWriteTimeUtc.ToString(
                "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture));

        return ExitCodes.Success;
    }

    public int ShowStoragePath(TextWriter output)
    {
        output.WriteLine(_expenseRepository.FilePath);
        return ExitCodes.Success;
    }

    public async Task<int> InitStorageAsync(
        TextWriter output,
        CancellationToken cancellationToken = default)
    {
        var path = _expenseRepository.FilePath;
        var directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (File.Exists(path))
        {
            WriteSuccess(
                output,
                CliMessages.StorageAlreadyExists,
                path);

            return ExitCodes.Success;
        }

        await File.WriteAllTextAsync(
            path,
            "[]",
            cancellationToken);

        WriteSuccess(
            output,
            CliMessages.StorageInitialized,
            path);

        return ExitCodes.Success;
    }
}
#endregion