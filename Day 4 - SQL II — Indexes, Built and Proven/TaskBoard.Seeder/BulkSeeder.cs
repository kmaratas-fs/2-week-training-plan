using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.Models;

namespace TaskBoard.Seeder;

public static class BulkSeeder
{
    private const int BatchSize = 5_000;

    private static readonly string[] FirstNames =
    [
        "James", "Mary", "Robert", "Patricia", "John", "Jennifer", "Michael", "Linda",
        "David", "Elizabeth", "William", "Barbara", "Richard", "Susan", "Joseph", "Jessica",
        "Thomas", "Sarah", "Charles", "Karen"
    ];

    private static readonly string[] LastNames =
    [
        "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis",
        "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson", "Thomas"
    ];

    private static readonly string[] Verbs =
    [
        "Fix", "Refactor", "Implement", "Investigate", "Optimize", "Document", "Review",
        "Migrate", "Test", "Deploy", "Update", "Remove", "Add", "Configure", "Debug"
    ];

    private static readonly string[] Subjects =
    [
        "login flow", "payment gateway", "task board grid", "user profile page", "email notifications",
        "search indexing", "caching layer", "rate limiter", "API pagination", "background job queue",
        "audit logging", "file upload", "dashboard charts", "session handling", "webhook delivery",
        "database connection pool", "CI pipeline", "docker image", "error handling middleware", "auth tokens"
    ];

    private static readonly TaskItemStatus[] Statuses =
    [
        TaskItemStatus.Todo, TaskItemStatus.InProgress, TaskItemStatus.Done
    ];

    private static readonly TaskItemPriority[] Priorities =
    [
        TaskItemPriority.Low, TaskItemPriority.Medium, TaskItemPriority.High
    ];

    public static async Task RunAsync(TaskBoardContext context, int count, bool force)
    {
        var existingCount = await context.TaskItems.CountAsync();
        if (existingCount > 100 && !force)
        {
            Console.WriteLine(
                $"[WARN] TaskItems already has {existingCount} rows, which looks like it was already bulk-seeded. " +
                "Pass --force to insert more rows anyway.");
            return;
        }

        var random = new Random();
        var userIds = await EnsureUsersAsync(context, random);

        Console.WriteLine($"[INFO] Seeding {count:N0} TaskItems using {userIds.Count} users...");

        context.ChangeTracker.AutoDetectChangesEnabled = false;

        var startedAt = DateTime.UtcNow;
        var now = DateTime.UtcNow;

        await using var transaction = await context.Database.BeginTransactionAsync();

        var batch = new List<TaskItem>(BatchSize);
        for (var i = 1; i <= count; i++)
        {
            batch.Add(CreateTaskItem(i, userIds, random, now));

            if (batch.Count == BatchSize)
            {
                await FlushBatchAsync(context, batch);
                Console.WriteLine($"[INFO] Inserted {i:N0} / {count:N0} rows...");
            }
        }

        if (batch.Count > 0)
        {
            await FlushBatchAsync(context, batch);
        }

        await transaction.CommitAsync();
        context.ChangeTracker.AutoDetectChangesEnabled = true;

        var elapsed = DateTime.UtcNow - startedAt;
        Console.WriteLine($"[INFO] Done. Inserted {count:N0} TaskItems in {elapsed.TotalSeconds:N1}s.");
    }

    private static async Task FlushBatchAsync(TaskBoardContext context, List<TaskItem> batch)
    {
        await context.TaskItems.AddRangeAsync(batch);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        batch.Clear();
    }

    private static async Task<List<int>> EnsureUsersAsync(TaskBoardContext context, Random random)
    {
        var users = await context.Users.ToListAsync();

        var existingNames = users.Select(u => u.Name).ToHashSet();
        var newUsers = new List<User>();

        while (users.Count + newUsers.Count < 40)
        {
            var name = $"{FirstNames[random.Next(FirstNames.Length)]} {LastNames[random.Next(LastNames.Length)]}";
            if (existingNames.Add(name))
            {
                newUsers.Add(new User { Name = name });
            }
        }

        if (newUsers.Count > 0)
        {
            await context.Users.AddRangeAsync(newUsers);
            await context.SaveChangesAsync();
            users.AddRange(newUsers);
        }

        // Return plain IDs (not tracked entities) so batches can be flushed with
        // ChangeTracker.Clear() without EF re-inserting detached User navigations.
        return users.Select(u => u.Id).ToList();
    }

    private static TaskItem CreateTaskItem(int index, List<int> userIds, Random random, DateTime now)
    {
        var status = Statuses[random.Next(Statuses.Length)];
        var createdAt = now.AddDays(-random.Next(0, 730)).AddMinutes(-random.Next(0, 1440));

        DateTime? dueDate = random.Next(0, 10) == 0
            ? null
            : createdAt.AddDays(random.Next(-5, 30));

        DateTime? updatedAt = status == TaskItemStatus.Todo
            ? null
            : createdAt.AddDays(random.Next(0, 20)).AddMinutes(random.Next(0, 1440));

        // ~15% of tasks are unassigned, matching the shape of the Day 1 seed data.
        int? assignedUserId = random.Next(0, 100) < 15 ? null : userIds[random.Next(userIds.Count)];

        return new TaskItem
        {
            Title = $"{Verbs[random.Next(Verbs.Length)]} {Subjects[random.Next(Subjects.Length)]} #{index}",
            Description = random.Next(0, 100) < 30 ? null : $"Auto-generated seed task #{index} for index benchmarking.",
            Status = status,
            Priority = Priorities[random.Next(Priorities.Length)],
            DueDate = dueDate,
            CreatedAt = createdAt,
            UpdatedAt = updatedAt,
            AssignedUserId = assignedUserId, // Index benchmarking for uniqe number of data per user
        };
    }
}
