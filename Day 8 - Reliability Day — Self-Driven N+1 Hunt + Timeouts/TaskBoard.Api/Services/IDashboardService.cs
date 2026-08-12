using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;

namespace TaskBoard.Api.Services;

public interface IDashboardService
{
    Task<ApiResponse<DashboardResponse>> GetDashboardAsync(int upstreamDelayMs, CancellationToken cancellationToken);
}
