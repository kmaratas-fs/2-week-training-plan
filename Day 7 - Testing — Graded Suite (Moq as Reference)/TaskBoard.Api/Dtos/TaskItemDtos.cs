using System.ComponentModel.DataAnnotations;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Dtos;

public record TaskItemResponse(
    
    int Id,

    string Title,
    
    string? Description,
    
    TaskItemStatus Status,
    
    TaskItemPriority Priority,
    
    DateTime? DueDate,
    
    DateTime CreatedAt,
    
    DateTime? UpdatedAt
);

public record CreateTaskItemRequest(
    
    [Required, MaxLength(200)] 
    string Title,
    
    [MaxLength(2000)] 
    string? Description,
    
    TaskItemPriority Priority = TaskItemPriority.Medium,
    
    DateTime? DueDate = null
);

public record UpdateTaskItemRequest(
    
    [Required, MaxLength(200)] 
    string Title,
    
    [MaxLength(2000)] 
    string? Description,
    
    TaskItemStatus Status,
    
    TaskItemPriority Priority,
    
    DateTime? DueDate
);

public record UpdateTaskStatusRequest(TaskItemStatus Status);

public record TaskApprovalResponse(

    int Id,

    string Title,

    TaskApprovalStatus ApprovalStatus,

    DateTime? ApprovedAt
);
