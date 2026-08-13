using Microsoft.AspNetCore.Mvc;
using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Controllers;

[Route("api/dashboard")]
public class DashboardController : BaseController
{
    private readonly IDashboardService _service;

    public DashboardController(IDashboardService service)
    {
        _service = service;
    }

    /// <summary>
    /// Aggregates two internal services. Returns 200 with a degraded payload when one
    /// upstream times out, 503 with a structured body when both do - never a bare 500,
    /// and never longer than the configured client timeout.
    /// </summary>
    /// <param name="upstreamDelayMs">
    /// How long the user-activity upstream should stall. Above the client timeout it
    /// trips the fallback; below it, both sections come back Ok.
    /// </param>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<DashboardResponse>>> GetDashboard(
        [FromQuery] int upstreamDelayMs = 5000,
        CancellationToken cancellationToken = default)
    {
        var response = await _service.GetDashboardAsync(upstreamDelayMs, cancellationToken);
        return AssertResponse(response);
    }
}
