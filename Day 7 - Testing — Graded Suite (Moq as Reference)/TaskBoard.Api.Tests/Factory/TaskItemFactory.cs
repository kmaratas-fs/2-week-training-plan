using TaskBoard.Api.Models;

namespace TaskBoard.Api.Tests.Factory.Services;

internal static class TaskItemFactory
{
    // Creates count tasks with one minute apart.
    public static List<TaskItem> Sequence(
        int count,
        TaskItemStatus status = TaskItemStatus.Todo,
        TaskItemPriority priority = TaskItemPriority.Medium,
        int startId = 1
    ) =>
        Enumerable.Range(0, count)
            .Select(i => Create(startId + i, $"Task {i + 1}", Epoch.AddMinutes(i + 1), status, priority))
            .ToList();


    // Creates count tasks that all share one CreatedAt value.
    public static List<TaskItem> Tied(int count) =>
        Enumerable.Range(1, count)
            .Select(i => Create(i, $"Tied {i}", Epoch))
            .ToList();


    // Fixed clock for predictable test data
    private static readonly DateTime Epoch = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static TaskItem Create(
        int id,
        string title,
        DateTime createdAt,
        TaskItemStatus status = TaskItemStatus.Todo,
        TaskItemPriority priority = TaskItemPriority.Medium
    ) => new()
        {
            Id = id,
            Title = title,
            CreatedAt = createdAt,
            Status = status,
            Priority = priority
        };
}
