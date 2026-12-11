using System.Diagnostics.CodeAnalysis;

using ExpenseTracker.Application;
using ExpenseTracker.Cli;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Cli;

#region Program
/// <summary>
/// Process entry point. Startup glue is excluded from coverage because it only
/// composes the host and delegates to <see cref="ExpenseTrackerCli"/>.
/// </summary>
[ExcludeFromCodeCoverage]
public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(
            new HostApplicationBuilderSettings
            {
                Args = []
            });

        builder.Logging.ClearProviders();
        builder.Logging.AddConsole(options =>
        {
            // Keep stdout reserved for command output; diagnostics go to stderr.
            options.LogToStandardErrorThreshold = LogLevel.Trace;
        });
        // Expected command failures are rendered by the CLI itself; keep stderr
        // free of diagnostic noise unless something unexpected happens.
        builder.Logging.SetMinimumLevel(LogLevel.Error);

        builder.Services.AddApplication(builder.Configuration);
        builder.Services.AddCli();

        using var host = builder.Build();

        var cli = host.Services.GetRequiredService<ExpenseTrackerCli>();

        try
        {
            return await cli.InvokeAsync(args);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Error: {exception.Message}");
            return ExitCodes.Failure;
        }
    }
}
#endregion