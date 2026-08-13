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
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        stopwatch.Start();

        Console.WriteLine("================================================");

        Console.WriteLine($"GetTaskItems called with pageNumber={pageNumber}, pageSize={pageSize}");

        Console.WriteLine("================================================");

        var response = await _service.GetTaskItemsAsync(pageNumber, pageSize);

        stopwatch.Stop();
        
        Console.WriteLine("================================================");

        Console.WriteLine($"GetTaskItems: {stopwatch.ElapsedMilliseconds} ms");

        Console.WriteLine("================================================");
        
        return AssertResponse(response);
    }
}
