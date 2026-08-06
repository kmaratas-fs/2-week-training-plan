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
        int pageNumber,
        int pageSize)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var query = _repository.GetQueryable();

        var totalCount = await query.CountAsync();

        query = query
            .OrderBy(t => t.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize);

        var items = await query.ToListAsync();

        return PaginatedApiResponse<TaskItemResponse>.Ok(
            items.Select(t => t.ToResponse()), 
            pageNumber, 
            pageSize, 
            totalCount
        );
    }
}
