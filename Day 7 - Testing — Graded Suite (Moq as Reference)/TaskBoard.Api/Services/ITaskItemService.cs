using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface ITaskItemService
{
    Task<PaginatedApiResponse<TaskItemResponse>> GetTaskItemsAsync(
        TaskItemStatus? status,
        TaskItemPriority? priority,
        int pageNumber,
        int pageSize);

    Task<ApiResponse<TaskItemResponse>> GetTaskItemAsync(int id);

    Task<ApiResponse<TaskItemResponse>> CreateTaskItemAsync(CreateTaskItemRequest request);

    Task<ApiResponse> UpdateTaskItemAsync(int id, UpdateTaskItemRequest request);

    Task<ApiResponse> UpdateTaskStatusAsync(int id, UpdateTaskStatusRequest request);

    Task<ApiResponse> DeleteTaskItemAsync(int id);
}
