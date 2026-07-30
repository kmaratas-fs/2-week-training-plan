using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(TaskBoardContext context)
    {
        Console.WriteLine("[INFO] Seeding database...");

        if (await context.TaskItems.AnyAsync())
        {
            Console.WriteLine("[INFO] Database already seeded. Skipping seeding.");
            return;
        }

        var now = DateTime.UtcNow;

        var tasks = new List<TaskItem>
        {
            new()
            {
                Title = "Set up project repository",
                Description = "Initialize the git repository and push the starter solution.",
                Status = TaskItemStatus.Done,
                Priority = TaskItemPriority.High,
                DueDate = now.AddDays(-12),
                CreatedAt = now.AddDays(-14),
                UpdatedAt = now.AddDays(-12)
            },
            new()
            {
                Title = "Design database schema",
                Description = "Model the TaskItem entity and relationships.",
                Status = TaskItemStatus.Done,
                Priority = TaskItemPriority.High,
                DueDate = now.AddDays(-10),
                CreatedAt = now.AddDays(-13),
                UpdatedAt = now.AddDays(-10)
            },
            new()
            {
                Title = "Implement task repository",
                Description = "Add EF Core repository with CRUD operations.",
                Status = TaskItemStatus.Done,
                Priority = TaskItemPriority.Medium,
                DueDate = now.AddDays(-8),
                CreatedAt = now.AddDays(-11),
                UpdatedAt = now.AddDays(-8)
            },
            new()
            {
                Title = "Build task service layer",
                Description = "Wrap repository calls and return standardized API responses.",
                Status = TaskItemStatus.InProgress,
                Priority = TaskItemPriority.High,
                DueDate = now.AddDays(2),
                CreatedAt = now.AddDays(-9),
                UpdatedAt = now.AddDays(-1)
            },
            new()
            {
                Title = "Add pagination to GetAll endpoint",
                Description = "Support page number and page size query parameters.",
                Status = TaskItemStatus.InProgress,
                Priority = TaskItemPriority.Medium,
                DueDate = now.AddDays(3),
                CreatedAt = now.AddDays(-6),
                UpdatedAt = now.AddDays(-1)
            },
            new()
            {
                Title = "Write unit tests for TaskItemService",
                Description = null,
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.Medium,
                DueDate = now.AddDays(5),
                CreatedAt = now.AddDays(-5),
                UpdatedAt = null
            },
            new()
            {
                Title = "Add Swagger response examples",
                Description = "Document sample payloads for each endpoint.",
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.Low,
                DueDate = now.AddDays(7),
                CreatedAt = now.AddDays(-4),
                UpdatedAt = null
            },
            new()
            {
                Title = "Set up CI pipeline",
                Description = "Run build and tests on every pull request.",
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.Medium,
                DueDate = now.AddDays(10),
                CreatedAt = now.AddDays(-3),
                UpdatedAt = null
            },
            new()
            {
                Title = "Review error handling strategy",
                Description = null,
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.Low,
                DueDate = null,
                CreatedAt = now.AddDays(-2),
                UpdatedAt = null
            },
            new()
            {
                Title = "Plan week 2 training topics",
                Description = "Outline advanced EF Core and auth topics for next week.",
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.High,
                DueDate = now.AddDays(1),
                CreatedAt = now.AddDays(-1),
                UpdatedAt = null
            }
        };

        await context.TaskItems.AddRangeAsync(tasks);
        await context.SaveChangesAsync();

        Console.WriteLine("[INFO] Database seeding completed.");
    }
}
