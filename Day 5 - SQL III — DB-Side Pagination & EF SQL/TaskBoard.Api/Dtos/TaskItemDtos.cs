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