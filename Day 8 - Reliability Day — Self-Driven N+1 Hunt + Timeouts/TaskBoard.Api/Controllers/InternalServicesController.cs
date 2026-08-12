using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data.Repositories;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Models;
using TaskBoard.Api.Repositories;

namespace TaskBoard.Api.Controllers;

/// <summary>
/// Stand-ins for two internal services the dashboard depends on.
/// Hosted in-process only to keep the exercise self-contained — from the
/// dashboard's point of view these are ordinary HTTP upstreams.
/// </summary>
[Route("internal")]
public class InternalServicesController : BaseController
{
    private readonly ITaskItemRepository _repository;
    private readonly IUserRepository _userRepository;

    public InternalServicesController(ITaskItemRepository repository, IUserRepository userRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
    }

    /// <summary>
    /// The healthy upstream — answers quickly.
    /// </summary>
    [HttpGet("task-stats")]
    public async Task<ActionResult<TaskStatsDto>> GetTaskStats(CancellationToken cancellationToken)
    {
        var query = _repository.GetQueryable().AsNoTracking();
        var now = DateTime.UtcNow;

        var total = await query.CountAsync(cancellationToken);
        var completed = await query.CountAsync(t => t.Status == TaskItemStatus.Done, cancellationToken);
        var overdue = await query.CountAsync(
            t => t.DueDate != null && t.DueDate < now && t.Status != TaskItemStatus.Done,
            cancellationToken);

        return Ok(new TaskStatsDto(total, completed, overdue));
    }

    /// <summary>
    /// The unreliable upstream — sleeps for <paramref name="delayMs"/> before answering,
    /// so the caller's timeout can be exercised on demand.
    /// </summary>
    [HttpGet("user-activity")]
    public async Task<ActionResult<UserActivityDto>> GetUserActivity(
        [FromQuery] int delayMs = 5000,
        CancellationToken cancellationToken = default)
    {
        // Honours the token, so an aborted caller stops this work immediately.
        await Task.Delay(delayMs, cancellationToken);

        var activeUsers = await _userRepository.GetQueryable()
            .AsNoTracking()
            .CountAsync(cancellationToken);

        return Ok(new UserActivityDto(activeUsers, DateTime.UtcNow));
    }
}
