using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Extensions;
using TaskBoard.Api.Models;
using TaskBoard.Api.Repositories;

namespace TaskBoard.Api.Services;

public class ApproveTaskService : IApproveTaskService
{
    private readonly ITaskItemRepository _repository;

    public ApproveTaskService(ITaskItemRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<TaskApprovalResponse>> ApproveTaskAsync(int id)
    {
        var task = await _repository.GetById(id);

        if (task is null)
        {
            throw new TaskNotFoundException(id);
        }

        if (task.ApprovalStatus == TaskApprovalStatus.Approved)
        {
            return ApiResponse<TaskApprovalResponse>.Conflict($"Task {id} has already been approved.");
        }

        task.ApprovalStatus = TaskApprovalStatus.Approved;
        task.ApprovedAt = DateTime.UtcNow;
        task.UpdatedAt = task.ApprovedAt;

        _repository.Update(task);
        await _repository.SaveChangesAsync();

        return ApiResponse<TaskApprovalResponse>.Ok(task.ToApprovalResponse());
    }
}
