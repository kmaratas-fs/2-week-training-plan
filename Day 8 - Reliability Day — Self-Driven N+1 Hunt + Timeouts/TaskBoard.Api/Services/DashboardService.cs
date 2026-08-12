using System.Diagnostics;
using System.Net.Http.Json;
using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;

namespace TaskBoard.Api.Services;

/// <summary>
/// Aggregates two internal services. Neither upstream is allowed to hang the request:
/// each client carries its own timeout, and a timed-out upstream degrades to a
/// fallback section instead of throwing.
/// </summary>
public class DashboardService : IDashboardService
{
    public const string TaskStatsClient = "TaskStatsClient";
    public const string UserActivityClient = "UserActivityClient";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<DashboardService> _logger;

    public DashboardService(IHttpClientFactory httpClientFactory, ILogger<DashboardService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<ApiResponse<DashboardResponse>> GetDashboardAsync(
        int upstreamDelayMs,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        // Fire both upstreams together — total latency is the slower of the two,
        // and each is capped by its own client timeout.
        var statsTask = FetchAsync<TaskStatsDto>(
            TaskStatsClient, "internal/task-stats", cancellationToken);

        var activityTask = FetchAsync<UserActivityDto>(
            UserActivityClient, $"internal/user-activity?delayMs={upstreamDelayMs}", cancellationToken);

        await Task.WhenAll(statsTask, activityTask);

        var stats = await statsTask;
        var activity = await activityTask;

        stopwatch.Stop();

        var degraded = stats.Status != SourceStatus.Ok || activity.Status != SourceStatus.Ok;

        var payload = new DashboardResponse(degraded, stats, activity, stopwatch.ElapsedMilliseconds);

        // Nothing came back at all — say so honestly with a 503, but still return the
        // structured body explaining which upstream failed and why.
        if (stats.Status != SourceStatus.Ok && activity.Status != SourceStatus.Ok)
        {
            _logger.LogError("Dashboard unavailable — both upstreams failed.");
            return ApiResponse<DashboardResponse>.ServiceUnavailable(
                payload, "Both internal services are unavailable.");
        }

        return ApiResponse<DashboardResponse>.Ok(
            payload,
            degraded ? "Partial results — one internal service did not respond in time." : null);
    }

    private async Task<DashboardSection<T>> FetchAsync<T>(
        string clientName,
        string path,
        CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient(clientName);

        try
        {
            using var response = await client.GetAsync(path, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("{Client} returned {StatusCode}.", clientName, (int)response.StatusCode);
                return new DashboardSection<T>(
                    SourceStatus.Failed, default, $"Upstream returned {(int)response.StatusCode}.");
            }

            var data = await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            return new DashboardSection<T>(SourceStatus.Ok, data, null);
        }
        // The filter is the important part: only treat this as a timeout when the *caller*
        // is still waiting. If cancellationToken fired, the client hung up — let it propagate
        // so we abort instead of building a fallback nobody will read.
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("{Client} timed out after {Timeout}s.", clientName, client.Timeout.TotalSeconds);
            return new DashboardSection<T>(
                SourceStatus.TimedOut, default, $"Timed out after {client.Timeout.TotalSeconds:0.#}s.");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "{Client} was unreachable.", clientName);
            return new DashboardSection<T>(SourceStatus.Failed, default, "Upstream unreachable.");
        }
    }
}
