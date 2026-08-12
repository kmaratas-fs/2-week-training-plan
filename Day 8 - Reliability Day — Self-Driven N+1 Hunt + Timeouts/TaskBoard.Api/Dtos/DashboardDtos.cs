namespace TaskBoard.Api.Dtos;

/// <summary>
/// Payload of the fast internal service (/internal/task-stats).
/// </summary>
public record TaskStatsDto(int TotalTasks, int CompletedTasks, int OverdueTasks);

/// <summary>
/// Payload of the slow internal service (/internal/user-activity).
/// </summary>
public record UserActivityDto(int ActiveUsers, DateTime LastActivityAt);

public enum SourceStatus
{
    Ok,
    TimedOut,
    Failed
}

/// <summary>
/// One upstream's contribution to the dashboard. Data is null unless Status is Ok,
/// so a caller can always tell real data from a fallback.
/// </summary>
public record DashboardSection<T>(SourceStatus Status, T? Data, string? Note);

public record DashboardResponse(
    bool Degraded,
    DashboardSection<TaskStatsDto> TaskStats,
    DashboardSection<UserActivityDto> UserActivity,
    long ElapsedMs);
