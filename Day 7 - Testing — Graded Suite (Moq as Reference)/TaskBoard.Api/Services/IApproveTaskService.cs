using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;

namespace TaskBoard.Api.Services;

public interface IApproveTaskService
{
    /// <summary>
    /// Approves a pending task.
    /// </summary>
    /// <returns>
    /// A success response carrying the approved task, or a conflict response when the
    /// task has already been approved.
    /// </returns>
    /// <exception cref="TaskNotFoundException">No task exists with the given id.</exception>
    Task<ApiResponse<TaskApprovalResponse>> ApproveTaskAsync(int id);
}
