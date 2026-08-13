using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskBoard.Api.Data;

namespace TaskBoard.Seeder;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        if (args.Length == 0)
        {
            PrintUsage();
            return 1;
        }

        var command = args[0];
        var commandArgs = args[1..];

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.WriteLine("[ERROR] No 'DefaultConnection' connection string found in appsettings.json.");
            return 1;
        }

        var options = new DbContextOptionsBuilder<TaskBoardContext>()
            .UseNpgsql(connectionString, npgsqlOptions => npgsqlOptions.CommandTimeout(120))
            .Options;

        await using var context = new TaskBoardContext(options);

        switch (command.ToLowerInvariant())
        {
            case "seed":
                return await RunSeedAsync(context, commandArgs);

            case "measure-query":
                return await RunMeasureQueryAsync(context, commandArgs);

            default:
                Console.WriteLine($"[ERROR] Unknown command: '{command}'.");
                PrintUsage();
                return 1;
        }
    }

    private static async Task<int> RunSeedAsync(TaskBoardContext context, string[] args)
    {
        var count = 100_000;
        var users = 1_000;
        var force = false;

        foreach (var arg in args)
        {
            if (arg.StartsWith("--count=", StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(arg["--count=".Length..], out count) || count <= 0)
                {
                    Console.WriteLine($"[ERROR] Invalid --count value: '{arg}'.");
                    return 1;
                }
            }
            else if (arg.StartsWith("--users=", StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(arg["--users=".Length..], out users) || users <= 0)
                {
                    Console.WriteLine($"[ERROR] Invalid --users value: '{arg}'.");
                    return 1;
                }
            }
            else if (arg.Equals("--force", StringComparison.OrdinalIgnoreCase))
            {
                force = true;
            }
            else
            {
                Console.WriteLine(
                    $"[ERROR] Unrecognized argument: '{arg}'. Supported: --count=<n>, --users=<n>, --force.");
                return 1;
            }
        }

        await BulkSeeder.RunAsync(context, count, users, force);
        return 0;
    }

    private static async Task<int> RunMeasureQueryAsync(TaskBoardContext context, string[] args)
    {
        int? assignedUserId = null;

        foreach (var arg in args)
        {
            if (arg.StartsWith("--user-id=", StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(arg["--user-id=".Length..], out var parsedUserId))
                {
                    Console.WriteLine($"[ERROR] Invalid --user-id value: '{arg}'.");
                    return 1;
                }

                assignedUserId = parsedUserId;
            }
            else
            {
                Console.WriteLine($"[ERROR] Unrecognized argument: '{arg}'. Supported: --user-id=<n>.");
                return 1;
            }
        }

        await QueryBenchmark.RunAsync(context, assignedUserId);
        return 0;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run -- seed [--count=<n>] [--users=<n>] [--force]");
        Console.WriteLine("  dotnet run -- measure-query [--user-id=<n>]");
        Console.WriteLine("  dotnet run -- reset");
    }
}
