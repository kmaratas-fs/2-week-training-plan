using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.Common;
using TaskBoard.Api.Data;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[Route("api/tasks")]
public class TaskItemsController : BaseController
{
    private readonly ITaskItemService _service;
    private readonly QueryCountInterceptor _queryCounter;

    public TaskItemsController(ITaskItemService service, QueryCountInterceptor queryCounter)
    {
        _service = service;
        _queryCounter = queryCounter;
    }

    /// <summary>
    /// Self-driven n+1 hunt.
    /// </summary>
    /// <param name="optimized"></param>
    /// <returns></returns>
    [HttpGet("fetch-tasks-by-user")]
    public async Task<ActionResult<ApiResponse<int>>> LoopFetchTaskItems(CancellationToken cancellationToken)
    {
        bool optimized = true; // for test

        var stopwatch = Stopwatch.StartNew();

        var response = optimized
            ? await _service.FetchAllTasksofAllUsersV2(cancellationToken)
            : await _service.FetchAllTasksofAllUsers();

        stopwatch.Stop();

        Console.WriteLine($"=== {(optimized ? "V2 batched + AsNoTracking" : "V1 N+1")} ===");
        Console.WriteLine($"Queries  : {_queryCounter.Count}");
        Console.WriteLine($"Elapsed  : {stopwatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Total Users and Tasks Count   : {response.Data?.Count ?? 0} users, {response.Data?.Sum(u => u.Tasks.Count) ?? 0} tasks");
        Console.WriteLine($"Success  : {response.Success} {response.Message}");

        return AssertResponse(response.Success
            ? ApiResponse<int>.Ok(response.Data?.Count ?? 0)
            : ApiResponse<int>.Error(response.Message));
    }
}
