using Microsoft.EntityFrameworkCore;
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

        var dbPath = FindTaskboardDbPath();
        Console.WriteLine($"[INFO] Target database: {dbPath}");

        var options = new DbContextOptionsBuilder<TaskBoardContext>()
            .UseSqlite($"Data Source={dbPath}")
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
            else if (arg.Equals("--force", StringComparison.OrdinalIgnoreCase))
            {
                force = true;
            }
            else
            {
                Console.WriteLine($"[ERROR] Unrecognized argument: '{arg}'. Supported: --count=<n>, --force.");
                return 1;
            }
        }

        await BulkSeeder.RunAsync(context, count, force);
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
        Console.WriteLine("  dotnet run -- seed [--count=<n>] [--force]");
        Console.WriteLine("  dotnet run -- measure-query [--user-id=<n>]");
        Console.WriteLine("  dotnet run -- reset");
    }

    private static string FindTaskboardDbPath()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);

        while (dir is not null)
        {
            var candidate = Path.Combine(
                dir.FullName, "Day 8 - Reliability Day — Self-Driven N+1 Hunt + Timeouts", "TaskBoard.Api", "Data", "db", "taskboard.db");

            if (File.Exists(candidate))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        throw new FileNotFoundException(
            "Could not locate taskboard.db by walking up from the executable directory. Expected to find it " +
            "under '<repo-root>/Day 1 - Baselines & Project Setup/TaskBoard.Api/Data/db/taskboard.db'. " +
            "Run the Day 1 API at least once first so the database and its schema exist.");
    }
}
