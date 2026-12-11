using AwesomeAssertions;

using Xunit;
namespace ExpenseTracker.Cli.Tests.Commands;

#region ExpenseCliCommandHandler.Expenses.Spec
public sealed class ExpenseCliCommandHandlerExpensesSpec : IDisposable
{
    private static async Task<CliTestContext> CreateContextWithExpensesAsync()
    {
        var context = new CliTestContext();

        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--category",
            "Food",
            "--date",
            "2026-08-06");

        await context.RunAsync(
            "add",
            "--description",
            "Dinner",
            "--amount",
            "10",
            "--category",
            "Travel",
            "--date",
            "2026-08-07");

        return context;
    }

    private readonly string _directory;

    public ExpenseCliCommandHandlerExpensesSpec()
    {
        _directory = Path.Combine(
            Path.GetTempPath(),
            "expense-tracker-cli-tests",
            Guid.NewGuid().ToString("N"));

        Directory.CreateDirectory(_directory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public async Task Add_WithValidInput_AddsExpenseAndReturnsSuccess()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain(
            "Expense added successfully (ID: 1)");
        result.Error.Should().BeEmpty();

        context.Repository.Items.Should().ContainSingle();

        var expense = context.Repository.Items[0];
        expense.Description.Should().Be("Lunch");
        expense.Amount.Should().Be(20m);
        expense.Category.Should().Be("general");
        expense.Date.Should().Be(new DateOnly(2026, 8, 6));
    }

    [Fact]
    public async Task Add_WithCategoryAndDate_StoresBoth()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20.50",
            "--category",
            "Food",
            "--date",
            "2024-08-06");

        result.ExitCode.Should().Be(0);

        var expense = context.Repository.Items[0];
        expense.Category.Should().Be("Food");
        expense.Amount.Should().Be(20.50m);
        expense.Date.Should().Be(new DateOnly(2024, 8, 6));
    }

    [Fact]
    public async Task Add_WithoutDescription_ReturnsUsageError()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("add", "--amount", "20");

        result.ExitCode.Should().Be(2);
        result.Error.Should().StartWith("[USAGE] ");
        result.Error.Should().Contain("--description is required.");
        context.Repository.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Add_WithoutAmount_ReturnsUsageError()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "add",
            "--description",
            "Lunch");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain("--amount is required.");
    }

    [Fact]
    public async Task Add_WithNonNumericAmount_ReturnsUsageError()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "twenty");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain("Invalid amount 'twenty'");
    }

    [Fact]
    public async Task Add_WithNegativeAmount_ReturnsFailure()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "-20");

        result.ExitCode.Should().Be(1);
        result.Error.Should().Contain(
            "The amount must be greater than zero.");
        context.Repository.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Add_WithInvalidDate_ReturnsUsageError()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--date",
            "06/08/2024");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain("Invalid date '06/08/2024'");
    }

    [Fact]
    public async Task List_WithNoExpenses_PrintsEmptyMessage()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("list");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("No expenses found.");
    }

    [Fact]
    public async Task List_WithExpenses_PrintsTable()
    {
        var context = await CreateContextWithExpensesAsync();

        var result = await context.RunAsync("list");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("ID");
        result.Output.Should().Contain("DATE");
        result.Output.Should().Contain("DESCRIPTION");
        result.Output.Should().Contain("CATEGORY");
        result.Output.Should().Contain("AMOUNT");
        result.Output.Should().Contain("Lunch");
        result.Output.Should().Contain("Dinner");
        result.Output.Should().Contain("$20");
        result.Output.Should().Contain("$10");
    }

    [Fact]
    public async Task List_WithCategoryFilter_ReturnsOnlyMatchingExpenses()
    {
        var context = await CreateContextWithExpensesAsync();

        var result = await context.RunAsync(
            "list",
            "--category",
            "food");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Lunch");
        result.Output.Should().NotContain("Dinner");
    }

    [Fact]
    public async Task List_WithInvalidMonth_ReturnsUsageError()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("list", "--month", "13");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain("Invalid month '13'");
    }

    [Fact]
    public async Task Summary_PrintsTotalExpenses()
    {
        var context = await CreateContextWithExpensesAsync();

        var result = await context.RunAsync("summary");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Total expenses: $30");
        result.Output.Should().Contain("Expense count: 2");
    }

    [Fact]
    public async Task Summary_WithMonth_PrintsMonthTotal()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--date",
            "2026-08-06");
        await context.RunAsync(
            "add",
            "--description",
            "Dinner",
            "--amount",
            "10",
            "--date",
            "2026-08-07");

        var result = await context.RunAsync("summary", "--month", "8");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain(
            "Total expenses for August: $30");
    }

    [Fact]
    public async Task Summary_WithOtherYear_IncludesYearInOutput()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--date",
            "2025-08-06");

        var result = await context.RunAsync(
            "summary",
            "--month",
            "8",
            "--year",
            "2025");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain(
            "Total expenses for August 2025: $20");
    }

    [Fact]
    public async Task Summary_WithExceededBudget_PrintsWarning()
    {
        var context = await CreateContextWithExpensesAsync();

        await context.RunAsync(
            "budget",
            "set",
            "--month",
            "8",
            "--amount",
            "20");

        var result = await context.RunAsync("summary", "--month", "8");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("[WARNING] Budget exceeded by $10");
    }

    [Fact]
    public async Task Update_WithFields_UpdatesExpense()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20");

        var result = await context.RunAsync(
            "update",
            "--id",
            "1",
            "--description",
            "Dinner",
            "--amount",
            "35.50");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Expense 1 updated.");

        var expense = context.Repository.Items[0];
        expense.Description.Should().Be("Dinner");
        expense.Amount.Should().Be(35.50m);
    }

    [Fact]
    public async Task Update_WithoutAnyField_ReturnsUsageError()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20");

        var result = await context.RunAsync("update", "--id", "1");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain(
            "Provide at least one of --description, --amount, --category or --date.");
    }

    [Fact]
    public async Task Update_WithInvalidId_ReturnsUsageError()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "update",
            "--id",
            "abc",
            "--amount",
            "20");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain("Invalid expense ID 'abc'");
    }

    [Fact]
    public async Task Update_WithUnknownId_ReturnsFailure()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(
            "update",
            "--id",
            "99",
            "--amount",
            "20");

        result.ExitCode.Should().Be(1);
        result.Error.Should().Contain(
            "Expense with ID '99' was not found.");
    }

    [Fact]
    public async Task Delete_WithExistingExpense_DeletesExpense()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20");

        var result = await context.RunAsync("delete", "--id", "1");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Expense deleted successfully (ID: 1).");
        context.Repository.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task Delete_WithUnknownExpense_ReturnsFailure()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("delete", "--id", "99");

        result.ExitCode.Should().Be(1);
        result.Error.Should().Contain(
            "Expense with ID '99' was not found.");
    }

    [Fact]
    public async Task Delete_WithInvalidId_ReturnsUsageError()
    {
        var context = new CliTestContext();

        var result = await context.RunAsync("delete", "--id", "not-a-number");

        result.ExitCode.Should().Be(2);
        result.Error.Should().StartWith("[USAGE] ");
    }


    [Fact]
    public async Task Export_WritesCsvFileAndReportsCount()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--category",
            "Food",
            "--date",
            "2026-08-06");

        var path = Path.Combine(_directory, "expenses.csv");

        var result = await context.RunAsync(
            "export",
            "--output",
            path);

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Exported 1 expense(s) to");
        File.Exists(path).Should().BeTrue();

        var csv = await File.ReadAllTextAsync(path);
        csv.Should().Contain("Id,Date,Description,Amount,Category");
        csv.Should().Contain("1,2026-08-06,Lunch,20.00,Food");
    }

    [Fact]
    public async Task Export_WithFilter_ExportsOnlyMatchingRows()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--category",
            "Food",
            "--date",
            "2026-08-06");
        await context.RunAsync(
            "add",
            "--description",
            "Train",
            "--amount",
            "10",
            "--category",
            "Travel",
            "--date",
            "2026-08-07");

        var path = Path.Combine(_directory, "travel.csv");

        var result = await context.RunAsync(
            "export",
            "--output",
            path,
            "--category",
            "travel");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Exported 1 expense(s)");

        var csv = await File.ReadAllTextAsync(path);
        csv.Should().Contain("Train");
        csv.Should().NotContain("Lunch");
    }

    public static TheoryData<string[]> InvalidFilterCommands => new()
    {
        new[] { "list", "--year", "0" },
        new[] { "list", "--year", "10000" },
        new[] { "list", "--month", "13" },
        new[] { "summary", "--year", "0" },
        new[] { "summary", "--month", "0" },
        new[] { "summary", "--month", "abc" },
        new[] { "export", "--year", "0" },
        new[] { "export", "--month", "13" }
    };

    [Theory]
    [MemberData(nameof(InvalidFilterCommands))]
    public async Task InvalidFilterValues_ReturnUsageExitCode(string[] args)
    {
        var context = new CliTestContext();

        var result = await context.RunAsync(args);

        result.ExitCode.Should().Be(2);
        result.Error.Should().StartWith("[USAGE] ");
    }

    [Fact]
    public async Task Update_WithInvalidDate_ReturnsUsageError()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20");

        var result = await context.RunAsync(
            "update",
            "--id",
            "1",
            "--date",
            "06/08/2026");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain("Invalid date '06/08/2026'");
    }

    [Fact]
    public async Task Update_WithInvalidAmount_ReturnsUsageError()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20");

        var result = await context.RunAsync(
            "update",
            "--id",
            "1",
            "--amount",
            "twenty");

        result.ExitCode.Should().Be(2);
        result.Error.Should().Contain("Invalid amount 'twenty'");
    }

    [Fact]
    public async Task Summary_WithYearOnly_UsesYearBranch()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--date",
            "2025-08-06");

        var result = await context.RunAsync("summary", "--year", "2025");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain("Total expenses for 2025: $20");
    }

    [Fact]
    public async Task Summary_WithBudgetNotExceeded_ShowsRemaining()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20",
            "--date",
            "2026-08-06");
        await context.RunAsync(
            "budget",
            "set",
            "--month",
            "8",
            "--amount",
            "100");

        var result = await context.RunAsync("summary", "--month", "8");

        result.ExitCode.Should().Be(0);
        result.Output.Should().Contain(
            "Budget: $100 (remaining: $80)");
    }

    [Fact]
    public async Task Export_WhenOutputPathIsDirectory_ReturnsFailure()
    {
        var context = new CliTestContext();
        await context.RunAsync(
            "add",
            "--description",
            "Lunch",
            "--amount",
            "20");

        var result = await context.RunAsync(
            "export",
            "--output",
            Path.GetTempPath());

        result.ExitCode.Should().Be(1);
        result.Error.Should().StartWith("[ERROR] ");
    }
}
#endregion