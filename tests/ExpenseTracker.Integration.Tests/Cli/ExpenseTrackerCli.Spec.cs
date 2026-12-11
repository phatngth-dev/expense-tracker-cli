using AwesomeAssertions;

using ExpenseTracker.Application;
using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Infrastructure.Configuration;
using ExpenseTracker.Cli;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace ExpenseTracker.Integration.Tests.Cli;

#region ExpenseTrackerCli.Spec
public sealed class ExpenseTrackerCliSpec : IDisposable
{
    private readonly string _directory;

    public ExpenseTrackerCliSpec()
    {
        _directory = Path.Combine(
            Path.GetTempPath(),
            "expense-tracker-tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_directory);
    }

    private string FilePath => Path.Combine(_directory, "expenses.json");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private ServiceProvider BuildProvider(string? dataFilePath = null)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    [ExpenseTrackerStorage.DataFileEnvironmentVariable] =
                        dataFilePath ?? FilePath
                })
            .Build();

        var services = new ServiceCollection();

        services.AddLogging();
        services.AddApplication(configuration);
        services.AddCli();

        return services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateOnBuild = true,
                ValidateScopes = true
            });
    }

    private static async Task<InvocationResult> RunAsync(
        ExpenseTrackerCli cli,
        params string[] args)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = await cli.InvokeAsync(args, output, error);

        return new InvocationResult(
            exitCode,
            output.ToString(),
            error.ToString());
    }

    [Fact]
    public async Task FullWorkflow_ExercisesEveryCommand()
    {
        using var provider = BuildProvider();

        var cli = provider.GetRequiredService<ExpenseTrackerCli>();
        var repository = provider.GetRequiredService<IExpenseRepository>();

        var addLunch = await RunAsync(
            cli,
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--category",
            "Food",
            "--date",
            "2026-08-06");

        addLunch.ExitCode.Should().Be(0);
        addLunch.Output.Should().Contain(
            "Expense added successfully (ID: 1)");

        var addDinner = await RunAsync(
            cli,
            "add",
            "--description",
            "Dinner",
            "--amount",
            "10",
            "--category",
            "Food",
            "--date",
            "2026-08-07");

        addDinner.ExitCode.Should().Be(0);
        addDinner.Output.Should().Contain(
            "Expense added successfully (ID: 2)");

        var stored = await repository.GetAllAsync(ExpenseFilter.All);
        stored.Value.Should().HaveCount(2);

        var list = await RunAsync(cli, "list");

        list.ExitCode.Should().Be(0);
        list.Output.Should().Contain("Lunch");
        list.Output.Should().Contain("Dinner");
        list.Output.Should().Contain("Food");

        var summary = await RunAsync(cli, "summary");

        summary.ExitCode.Should().Be(0);
        summary.Output.Should().Contain("Total expenses: $30");

        var month = await RunAsync(
            cli,
            "summary",
            "--month",
            "8",
            "--year",
            "2026");

        month.ExitCode.Should().Be(0);
        month.Output.Should().Contain(
            "Total expenses for August: $30");

        var update = await RunAsync(
            cli,
            "update",
            "--id",
            "2",
            "--description",
            "Dinner out",
            "--amount",
            "25");

        update.ExitCode.Should().Be(0);
        update.Output.Should().Contain("Expense 2 updated.");

        var updatedList = await RunAsync(cli, "list");

        updatedList.Output.Should().Contain("Dinner out");
        updatedList.Output.Should().Contain("$25");

        var budget = await RunAsync(
            cli,
            "budget",
            "set",
            "--month",
            "8",
            "--year",
            "2026",
            "--amount",
            "40");

        budget.ExitCode.Should().Be(0);
        budget.Output.Should().Contain(
            "Budget for August 2026 set to $40.");

        var budgetList = await RunAsync(cli, "budget", "list");

        budgetList.ExitCode.Should().Be(0);
        budgetList.Output.Should().Contain("August");
        budgetList.Output.Should().Contain("$40");

        var summaryWithBudget = await RunAsync(
            cli,
            "summary",
            "--month",
            "8",
            "--year",
            "2026");

        summaryWithBudget.ExitCode.Should().Be(0);
        summaryWithBudget.Output.Should().Contain("[WARNING] Budget exceeded");
        summaryWithBudget.Output.Should().Contain("spent: $45");

        var exportPath = Path.Combine(_directory, "export.csv");

        var export = await RunAsync(
            cli,
            "export",
            "--output",
            exportPath);

        export.ExitCode.Should().Be(0);
        export.Output.Should().Contain("Exported 2 expense(s) to");
        File.Exists(exportPath).Should().BeTrue();
        (await File.ReadAllTextAsync(exportPath))
            .Should().Contain("Dinner out");

        var removeBudget = await RunAsync(
            cli,
            "budget",
            "remove",
            "--month",
            "8",
            "--year",
            "2026");

        removeBudget.ExitCode.Should().Be(0);
        removeBudget.Output.Should().Contain(
            "Budget for August 2026 removed.");

        var delete = await RunAsync(cli, "delete", "--id", "2");

        delete.ExitCode.Should().Be(0);
        delete.Output.Should().Contain("Expense deleted successfully (ID: 2).");

        var afterDelete = await RunAsync(cli, "list");

        afterDelete.ExitCode.Should().Be(0);
        afterDelete.Output.Should().Contain("Lunch");
        afterDelete.Output.Should().NotContain("Dinner out");
    }

    [Fact]
    public async Task DataPersists_AcrossProviderRestarts()
    {
        using (var firstProvider = BuildProvider())
        {
            var cli = firstProvider.GetRequiredService<ExpenseTrackerCli>();

            var add = await RunAsync(
                cli,
                "add",
                "--description",
                "Persisted lunch",
                "--amount",
                "12.50");

            add.ExitCode.Should().Be(0);
        }

        File.Exists(FilePath).Should().BeTrue();

        using (var secondProvider = BuildProvider())
        {
            var cli = secondProvider.GetRequiredService<ExpenseTrackerCli>();

            var list = await RunAsync(cli, "list");

            list.ExitCode.Should().Be(0);
            list.Output.Should().Contain("Persisted lunch");
            list.Output.Should().Contain("$12.5");
        }
    }

    [Fact]
    public async Task IdsContinueAcrossRestarts()
    {
        using (var firstProvider = BuildProvider())
        {
            var cli = firstProvider.GetRequiredService<ExpenseTrackerCli>();

            await RunAsync(cli, "add", "--description", "First", "--amount", "1");
            await RunAsync(cli, "add", "--description", "Second", "--amount", "2");
        }

        using (var secondProvider = BuildProvider())
        {
            var cli = secondProvider.GetRequiredService<ExpenseTrackerCli>();

            var add = await RunAsync(
                cli,
                "add",
                "--description",
                "Third",
                "--amount",
                "3");

            add.ExitCode.Should().Be(0);
            add.Output.Should().Contain(
                "Expense added successfully (ID: 3)");
        }
    }

    [Fact]
    public async Task CorruptedDataFile_ReturnsErrorResult()
    {
        await File.WriteAllTextAsync(FilePath, "{ not valid json");

        using var provider = BuildProvider();

        var cli = provider.GetRequiredService<ExpenseTrackerCli>();

        using var output = new StringWriter();
        using var error = new StringWriter();

        var exitCode = await cli.InvokeAsync(["list"], output, error);

        exitCode.Should().Be(1);
        error.ToString().Should().StartWith("[ERROR] ");
        error.ToString().Should().Contain("invalid start of a property name");
    }

    // ================================================
    // STORAGE COMMAND
    // ================================================

    [Fact]
    public async Task StoragePath_PrintsResolvedPathAndSucceeds()
    {
        using var provider = BuildProvider();
        var cli = provider.GetRequiredService<ExpenseTrackerCli>();

        var result = await RunAsync(cli, "storage", "path");

        result.ExitCode.Should().Be(0);
        result.Output.Trim().Should().Be(Path.GetFullPath(FilePath));
        result.Error.Should().BeEmpty();
    }

    [Fact]
    public async Task StorageInfo_WhenFileMissing_ReportsNotCreated()
    {
        using var provider = BuildProvider();
        var cli = provider.GetRequiredService<ExpenseTrackerCli>();

        var result = await RunAsync(cli, "storage", "info");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain(
            $"Storage file: {Path.GetFullPath(FilePath)}");
        result.Output.Should().Contain(
            $"Directory: {Path.GetDirectoryName(Path.GetFullPath(FilePath))}");
        result.Output.Should().Contain(
            $"File name: {Path.GetFileName(FilePath)}");
        result.Output.Should().Contain("Exists: no");
        result.Output.Should().Contain(
            "The storage file has not been created yet.");
    }

    [Fact]
    public async Task StorageWithoutSubcommand_ShowsInfo()
    {
        using var provider = BuildProvider();
        var cli = provider.GetRequiredService<ExpenseTrackerCli>();

        var result = await RunAsync(cli, "storage");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Storage file:");
    }

    [Fact]
    public async Task StorageInit_CreatesParentDirectoryAndFile()
    {
        var nestedPath = Path.Combine(
            _directory,
            "nested",
            "data",
            "expenses.json");

        using var provider = BuildProvider(nestedPath);
        var cli = provider.GetRequiredService<ExpenseTrackerCli>();

        var init = await RunAsync(cli, "storage", "init");

        init.ExitCode.Should().Be(0);
        init.Output.Should().Contain("[SUCCESS] Storage file created at");
        File.Exists(nestedPath).Should().BeTrue();
        Directory.Exists(Path.GetDirectoryName(nestedPath)).Should().BeTrue();
        (await File.ReadAllTextAsync(nestedPath)).Should().Be("[]");

        var list = await RunAsync(cli, "list");

        list.ExitCode.Should().Be(0);
        list.Output.Should().Contain("No expenses found.");

        var info = await RunAsync(cli, "storage", "info");

        info.ExitCode.Should().Be(0);
        info.Output.Should().Contain("Exists: yes");
        info.Output.Should().Contain("Size: 2 bytes");
    }

    [Fact]
    public async Task StorageInit_WhenFileExists_DoesNotOverwrite()
    {
        using var provider = BuildProvider();
        var cli = provider.GetRequiredService<ExpenseTrackerCli>();

        var first = await RunAsync(
            cli,
            "add",
            "--description",
            "Persisted lunch",
            "--amount",
            "12.50");

        first.ExitCode.Should().Be(0);

        var before = await File.ReadAllTextAsync(FilePath);

        var init = await RunAsync(cli, "storage", "init");

        init.ExitCode.Should().Be(0);
        init.Output.Should().Contain("[SUCCESS] Storage file already exists at");
        (await File.ReadAllTextAsync(FilePath)).Should().Be(before);
    }

    private sealed record InvocationResult(
        int ExitCode,
        string Output,
        string Error);
}
#endregion