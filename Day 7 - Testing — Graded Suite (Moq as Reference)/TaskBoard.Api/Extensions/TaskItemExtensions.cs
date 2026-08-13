using TaskBoard.Api.Dtos;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Extensions;

public static class TaskItemExtensions
{
    public static TaskItemResponse ToResponse(this TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status,
        task.Priority,
        task.DueDate,
        task.CreatedAt,
        task.UpdatedAt
    );

    public static TaskApprovalResponse ToApprovalResponse(this TaskItem task) => new(
        task.Id,
        task.Title,
        task.ApprovalStatus,
        task.ApprovedAt
    );
}
