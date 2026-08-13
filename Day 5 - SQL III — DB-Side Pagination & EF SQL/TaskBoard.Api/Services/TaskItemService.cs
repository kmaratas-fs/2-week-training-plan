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
    private readonly ILogger<TaskItemService> _logger;

    public TaskItemService(ITaskItemRepository repository, ILogger<TaskItemService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PaginatedApiResponse<TaskItemResponse>> GetTaskItemsAsync(
        int pageNumber,
        int pageSize,
        int? assignedUserId = null,
        TaskItemStatus? status = null)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var filtered = _repository.GetQueryable();

        if (assignedUserId is int userId)
        {
            filtered = filtered.Where(t => t.AssignedUserId == userId);
        }

        if (status is TaskItemStatus statusValue)
        {
            filtered = filtered.Where(t => t.Status == statusValue);
        }

        var pageQuery = filtered
            .OrderBy(t => t.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        _logger.LogInformation("Filtered query SQL:{NewLine}{Sql}", Environment.NewLine, filtered.ToQueryString());
        _logger.LogInformation("Pagination query SQL:{NewLine}{Sql}", Environment.NewLine, pageQuery.ToQueryString());

        var totalCount = await filtered.CountAsync();

        var items = await pageQuery.ToListAsync();

        return PaginatedApiResponse<TaskItemResponse>.Ok(
            items.Select(t => t.ToResponse()),
            pageNumber,
            pageSize,
            totalCount
        );
    }
}
