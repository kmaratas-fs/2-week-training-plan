using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(TaskBoardContext context, ILogger logger)
    {
        logger.LogInformation("Seeding database...");

        if (await context.TaskItems.AnyAsync() || await context.Users.AnyAsync())
        {
            logger.LogInformation("Database already seeded. Skipping seeding.");
            return;
        }

        var now = DateTime.UtcNow;

        // Two users (Katherine, Dorothy) are intentionally left with zero tasks,
        // and Grace Hopper is intentionally left with only Done tasks, to exercise
        // the "zero open tasks" cases for the Day 4 LEFT JOIN query.
        var adaLovelace = new User { Name = "Ada Lovelace" };
        var alanTuring = new User { Name = "Alan Turing" };
        var graceHopper = new User { Name = "Grace Hopper" };
        var margaretHamilton = new User { Name = "Margaret Hamilton" };
        var katherineJohnson = new User { Name = "Katherine Johnson" };
        var dorothyVaughan = new User { Name = "Dorothy Vaughan" };

        await context.Users.AddRangeAsync(
            adaLovelace, alanTuring, graceHopper, margaretHamilton, katherineJohnson, dorothyVaughan);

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
                UpdatedAt = now.AddDays(-12),
                AssignedUser = graceHopper
            },
            new()
            {
                Title = "Design database schema",
                Description = "Model the TaskItem entity and relationships.",
                Status = TaskItemStatus.Done,
                Priority = TaskItemPriority.High,
                DueDate = now.AddDays(-10),
                CreatedAt = now.AddDays(-13),
                UpdatedAt = now.AddDays(-10),
                AssignedUser = graceHopper
            },
            new()
            {
                Title = "Implement task repository",
                Description = "Add EF Core repository with CRUD operations.",
                Status = TaskItemStatus.Done,
                Priority = TaskItemPriority.Medium,
                DueDate = now.AddDays(-8),
                CreatedAt = now.AddDays(-11),
                UpdatedAt = now.AddDays(-8),
                AssignedUser = adaLovelace
            },
            new()
            {
                Title = "Build task service layer",
                Description = "Wrap repository calls and return standardized API responses.",
                Status = TaskItemStatus.InProgress,
                Priority = TaskItemPriority.High,
                DueDate = now.AddDays(2),
                CreatedAt = now.AddDays(-9),
                UpdatedAt = now.AddDays(-1),
                AssignedUser = adaLovelace
            },
            new()
            {
                Title = "Add pagination to GetAll endpoint",
                Description = "Support page number and page size query parameters.",
                Status = TaskItemStatus.InProgress,
                Priority = TaskItemPriority.Medium,
                DueDate = now.AddDays(3),
                CreatedAt = now.AddDays(-6),
                UpdatedAt = now.AddDays(-1),
                AssignedUser = alanTuring
            },
            new()
            {
                Title = "Write unit tests for TaskItemService",
                Description = null,
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.Medium,
                DueDate = now.AddDays(5),
                CreatedAt = now.AddDays(-5),
                UpdatedAt = null,
                AssignedUser = alanTuring
            },
            new()
            {
                Title = "Add Swagger response examples",
                Description = "Document sample payloads for each endpoint.",
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.Low,
                DueDate = now.AddDays(7),
                CreatedAt = now.AddDays(-4),
                UpdatedAt = null,
                AssignedUser = margaretHamilton
            },
            new()
            {
                Title = "Set up CI pipeline",
                Description = "Run build and tests on every pull request.",
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.Medium,
                DueDate = now.AddDays(10),
                CreatedAt = now.AddDays(-3),
                UpdatedAt = null,
                AssignedUser = null
            },
            new()
            {
                Title = "Review error handling strategy",
                Description = null,
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.Low,
                DueDate = null,
                CreatedAt = now.AddDays(-2),
                UpdatedAt = null,
                AssignedUser = null
            },
            new()
            {
                Title = "Plan week 2 training topics",
                Description = "Outline advanced EF Core and auth topics for next week.",
                Status = TaskItemStatus.Todo,
                Priority = TaskItemPriority.High,
                DueDate = now.AddDays(1),
                CreatedAt = now.AddDays(-1),
                UpdatedAt = null,
                AssignedUser = margaretHamilton
            }
        };

        await context.TaskItems.AddRangeAsync(tasks);
        await context.SaveChangesAsync();

        logger.LogInformation("Database seeding completed.");
    }
}
