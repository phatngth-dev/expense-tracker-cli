using AwesomeAssertions;

using ExpenseTracker.Application;
using ExpenseTracker.Application.Abstractions;
using ExpenseTracker.Application.Features.Budgets;
using ExpenseTracker.Application.Features.Expenses;
using ExpenseTracker.Application.Features.Exports;
using ExpenseTracker.Application.Infrastructure.Configuration;
using ExpenseTracker.Application.Infrastructure.Persistence;
using ExpenseTracker.Cli;
using ExpenseTracker.Cli.Commands;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace ExpenseTracker.Integration.Tests.DependencyInjection;

#region DependencyInjection.Spec
public sealed class DependencyInjectionSpec : IDisposable
{
    private readonly string _directory;

    public DependencyInjectionSpec()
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

    private static IConfiguration BuildConfiguration(string? dataFilePath = null)
    {
        var values = new Dictionary<string, string?>();

        if (dataFilePath is not null)
        {
            values[ExpenseTrackerStorage.DataFileEnvironmentVariable] =
                dataFilePath;
        }

        return new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();
    }

    private static ServiceProvider BuildProvider(IConfiguration configuration)
    {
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

    [Fact]
    public void AddApplication_RegistersCompleteApplicationGraph()
    {
        using var provider = BuildProvider(BuildConfiguration(FilePath));

        provider.GetRequiredService<AddExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ListExpenses.Handler>().Should().NotBeNull();
        provider.GetRequiredService<UpdateExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<DeleteExpense.Handler>().Should().NotBeNull();
        provider.GetRequiredService<SummarizeExpenses.Handler>()
            .Should().NotBeNull();
        provider.GetRequiredService<ExportExpenses.Handler>()
            .Should().NotBeNull();
        provider.GetRequiredService<SetBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ListBudgets.Handler>().Should().NotBeNull();
        provider.GetRequiredService<RemoveBudget.Handler>().Should().NotBeNull();
        provider.GetRequiredService<ExpenseCliCommandHandler>()
            .Should().NotBeNull();
        provider.GetRequiredService<ExpenseTrackerCli>().Should().NotBeNull();
    }

    [Fact]
    public void AddInfrastructure_UsesConfiguredDataFile()
    {
        using var provider = BuildProvider(BuildConfiguration(FilePath));

        var repository = provider.GetRequiredService<IExpenseTrackerRepository>();

        repository.Should().BeOfType<JsonExpenseRepository>();
        repository.FilePath.Should().Be(Path.GetFullPath(FilePath));
    }

    [Fact]
    public void AddInfrastructure_SharesOneInstanceAcrossRepositoryContracts()
    {
        using var provider = BuildProvider(BuildConfiguration(FilePath));

        var facade = provider.GetRequiredService<IExpenseTrackerRepository>();
        var expenses = provider.GetRequiredService<IExpenseRepository>();
        var budgets = provider.GetRequiredService<IBudgetRepository>();

        expenses.Should().BeSameAs(facade);
        budgets.Should().BeSameAs(facade);
    }

    [Fact]
    public void AddApplication_RegistersTimeProviderAsSingleton()
    {
        using var provider = BuildProvider(BuildConfiguration(FilePath));

        var first = provider.GetRequiredService<TimeProvider>();
        var second = provider.GetRequiredService<TimeProvider>();

        first.Should().BeSameAs(second);
        first.Should().BeSameAs(TimeProvider.System);
    }

    [Fact]
    public void AddInfrastructure_IsSingleton()
    {
        using var provider = BuildProvider(BuildConfiguration(FilePath));

        var first = provider.GetRequiredService<IExpenseRepository>();
        var second = provider.GetRequiredService<IExpenseRepository>();

        first.Should().BeSameAs(second);
    }

    [Fact]
    public void GetDataFilePath_WithoutConfiguration_DefaultsToCurrentDirectory()
    {
        var path = new ExpenseTrackerStorage(
            BuildConfiguration()).GetDataFilePath().Value;

        var expected = Path.GetFullPath(Path.Combine(
            Directory.GetCurrentDirectory(),
            ExpenseTrackerStorage.DefaultDataFileName));

        path.Should().Be(expected);
    }

    [Fact]
    public void GetDataFilePath_WithRelativePath_ResolvesAgainstCurrentDirectory()
    {
        var configuration = BuildConfiguration(
            Path.Combine("relative", "expenses.json"));

        var path = new ExpenseTrackerStorage(configuration).GetDataFilePath().Value;

        var expected = Path.GetFullPath(
            Path.Combine("relative", "expenses.json"));

        path.Should().Be(expected);
    }

    [Theory]
    [InlineData("~/expenses.json")]
    [InlineData("~\\expenses.json")]
    public void GetDataFilePath_WithHomePrefix_ExpandsToUserProfile(
        string configuredPath)
    {
        var configuration = BuildConfiguration(configuredPath);

        var path = new ExpenseTrackerStorage(configuration).GetDataFilePath().Value;

        var homeDirectory = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        path.Should().Be(Path.Combine(homeDirectory, "expenses.json"));
        Path.IsPathRooted(path).Should().BeTrue();
    }

    [Theory]
    [InlineData("~/nested/data/expenses.json")]
    [InlineData("~\\nested\\data\\expenses.json")]
    [InlineData("~/nested\\data/expenses.json")]
    public void GetDataFilePath_WithNestedHomePath_NormalisesSeparators(
        string configuredPath)
    {
        var configuration = BuildConfiguration(configuredPath);

        var path = new ExpenseTrackerStorage(configuration).GetDataFilePath().Value;

        var homeDirectory = Environment.GetFolderPath(
            Environment.SpecialFolder.UserProfile);

        path.Should().Be(Path.Combine(
            homeDirectory,
            "nested",
            "data",
            "expenses.json"));
    }

    [Fact]
    public void GetDataFilePath_WithAbsolutePath_ReturnsFullPath()
    {
        var path = new ExpenseTrackerStorage(
            BuildConfiguration(FilePath)).GetDataFilePath().Value;

        path.Should().Be(Path.GetFullPath(FilePath));
    }
}
#endregion