using System.ComponentModel.DataAnnotations;

namespace TaskBoard.Api.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;

    public TaskItemPriority Priority { get; set; } = TaskItemPriority.Medium;

    public DateTime? DueDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public TaskApprovalStatus ApprovalStatus { get; set; } = TaskApprovalStatus.Pending;

    public DateTime? ApprovedAt { get; set; }

    public int? AssignedUserId { get; set; }

    public User? AssignedUser { get; set; }
}
