using System.Diagnostics;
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
    private readonly ILogger<TaskItemsController> _logger;

    public TaskItemsController(ITaskItemService service, ILogger<TaskItemsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedApiResponse<TaskItemResponse>>> GetTaskItems(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? assignedUserId = null,
        [FromQuery] TaskItemStatus? status = null)
    {
        _logger.LogInformation(
            "GetTaskItems: pageNumber={PageNumber}, pageSize={PageSize}, assignedUserId={AssignedUserId}, status={Status}",
            pageNumber, pageSize, assignedUserId, status);

        var stopwatch = Stopwatch.StartNew();

        var response = await _service.GetTaskItemsAsync(pageNumber, pageSize, assignedUserId, status);

        stopwatch.Stop();

        _logger.LogInformation("GetTaskItems completed in {ElapsedMilliseconds} ms", stopwatch.ElapsedMilliseconds);

        return AssertResponse(response);
    }
}
