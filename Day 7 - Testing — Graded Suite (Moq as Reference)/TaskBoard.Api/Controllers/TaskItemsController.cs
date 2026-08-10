using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[Route("api/tasks")]
public class TaskItemsController : BaseController
{
    private readonly ITaskItemService _service;

    public TaskItemsController(ITaskItemService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedApiResponse<TaskItemResponse>>> GetTaskItems(
        [FromQuery] TaskItemStatus? status,
        [FromQuery] TaskItemPriority? priority,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var response = await _service.GetTaskItemsAsync(status, priority, pageNumber, pageSize);
        return AssertResponse(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<TaskItemResponse>>> GetTaskItem(int id)
    {
        var response = await _service.GetTaskItemAsync(id);
        return AssertResponse(response);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TaskItemResponse>>> CreateTaskItem(CreateTaskItemRequest request)
    {
        var response = await _service.CreateTaskItemAsync(request);
        return AssertResponse(response, nameof(GetTaskItem), new { id = response.Data?.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTaskItem(int id, UpdateTaskItemRequest request)
    {
        var response = await _service.UpdateTaskItemAsync(id, request);
        return AssertResponse(response);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateTaskStatus(int id, UpdateTaskStatusRequest request)
    {
        var response = await _service.UpdateTaskStatusAsync(id, request);
        return AssertResponse(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTaskItem(int id)
    {
        var response = await _service.DeleteTaskItemAsync(id);
        return AssertResponse(response);
    }
}
