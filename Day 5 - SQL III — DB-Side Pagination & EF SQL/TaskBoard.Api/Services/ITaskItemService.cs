using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface ITaskItemService
{
    Task<PaginatedApiResponse<TaskItemResponse>> GetTaskItemsAsync(
        int pageNumber,
        int pageSize,
        int? assignedUserId = null,
        TaskItemStatus? status = null);
}
