using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Extensions;
using TaskBoard.Api.Models;
using TaskBoard.Api.Repositories;

namespace TaskBoard.Api.Services;

public class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _repository;

    public TaskItemService(ITaskItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaginatedApiResponse<TaskItemResponse>> GetTaskItemsAsync(
        TaskItemStatus? status,
        TaskItemPriority? priority,
        int pageNumber,
        int pageSize)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var query = _repository.GetQueryable();

        if (status is not null)
        {
            query = query.Where(t => t.Status == status);
        }

        if (priority is not null)
        {
            query = query.Where(t => t.Priority == priority);
        }

        // Id breaks CreatedAt ties so paging is stable: without it the store may order
        // tied rows differently per query, repeating or dropping rows across pages.
        query = query
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PaginatedApiResponse<TaskItemResponse>.Ok(items.Select(t => t.ToResponse()), pageNumber, pageSize, totalCount);
    }

    public async Task<ApiResponse<TaskItemResponse>> GetTaskItemAsync(int id)
    {
        var task = await _repository.GetById(id);

        return task is null
            ? ApiResponse<TaskItemResponse>.NotFound($"Task {id} was not found.")
            : ApiResponse<TaskItemResponse>.Ok(task.ToResponse());
    }

    public async Task<ApiResponse<TaskItemResponse>> CreateTaskItemAsync(CreateTaskItemRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = TaskItemStatus.Todo,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(task);
        await _repository.SaveChangesAsync();

        return ApiResponse<TaskItemResponse>.Created(task.ToResponse());
    }

    public async Task<ApiResponse> UpdateTaskItemAsync(int id, UpdateTaskItemRequest request)
    {
        var task = await _repository.GetById(id);

        if (task is null)
        {
            return ApiResponse.NotFound($"Task {id} was not found.");
        }

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        _repository.Update(task);
        await _repository.SaveChangesAsync();

        return ApiResponse.NoContent();
    }

    public async Task<ApiResponse> UpdateTaskStatusAsync(int id, UpdateTaskStatusRequest request)
    {
        var task = await _repository.GetById(id);

        if (task is null)
        {
            return ApiResponse.NotFound($"Task {id} was not found.");
        }

        task.Status = request.Status;
        task.UpdatedAt = DateTime.UtcNow;

        _repository.Update(task);
        await _repository.SaveChangesAsync();

        return ApiResponse.NoContent();
    }

    public async Task<ApiResponse> DeleteTaskItemAsync(int id)
    {
        var task = await _repository.GetById(id);

        if (task is null)
        {
            return ApiResponse.NotFound($"Task {id} was not found.");
        }

        _repository.Delete(task);
        await _repository.SaveChangesAsync();

        return ApiResponse.NoContent();
    }
}
