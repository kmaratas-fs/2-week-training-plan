using Moq;
using TaskBoard.Api.Common;
using TaskBoard.Api.Models;
using TaskBoard.Api.Repositories;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Tests.Unit.Services;

public class ApproveTaskServiceTests
{
    private readonly Mock<ITaskItemRepository> _repository = new(MockBehavior.Strict);
    private readonly ApproveTaskService _service;

    public ApproveTaskServiceTests()
    {
        _service = new ApproveTaskService(_repository.Object);
    }

    private static TaskItem PendingTask(int id = 1) => new()
    {
        Id = id,
        Title = "Write the graded suite",
        Status = TaskItemStatus.Done,
        ApprovalStatus = TaskApprovalStatus.Pending,
        ApprovedAt = null
    };

    [Fact]
    public async Task ApproveTaskAsync_PendingTask_ApprovesAndSavesOnce()
    {
        var task = PendingTask();
        _repository.Setup(r => r.GetById(task.Id, false)).ReturnsAsync(task);
        _repository.Setup(r => r.Update(task));
        _repository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        var before = DateTime.UtcNow;
        var result = await _service.ApproveTaskAsync(task.Id);
        var after = DateTime.UtcNow;

        Assert.True(result.Success);
        Assert.Equal(ResponseStatus.Success, result.Status);
        Assert.NotNull(result.Data);
        Assert.Equal(TaskApprovalStatus.Approved, result.Data!.ApprovalStatus);

        // The entity itself was mutated, not just the response projection.
        Assert.Equal(TaskApprovalStatus.Approved, task.ApprovalStatus);
        Assert.NotNull(task.ApprovedAt);
        Assert.InRange(task.ApprovedAt!.Value, before, after);
        Assert.Equal(task.ApprovedAt, task.UpdatedAt);

        _repository.Verify(r => r.Update(task), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task ApproveTaskAsync_AlreadyApprovedTask_ReturnsConflictAndDoesNotSave()
    {
        var approvedAt = new DateTime(2026, 8, 1, 9, 30, 0, DateTimeKind.Utc);
        var task = PendingTask();
        task.ApprovalStatus = TaskApprovalStatus.Approved;
        task.ApprovedAt = approvedAt;

        _repository.Setup(r => r.GetById(task.Id, false)).ReturnsAsync(task);

        var result = await _service.ApproveTaskAsync(task.Id);

        Assert.False(result.Success);
        Assert.Equal(ResponseStatus.Conflict, result.Status);
        Assert.Null(result.Data);
        Assert.Equal($"Task {task.Id} has already been approved.", result.Message);

        // The original approval stamp is left untouched.
        Assert.Equal(approvedAt, task.ApprovedAt);

        _repository.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Never);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task ApproveTaskAsync_MissingTask_ThrowsAndDoesNotSave()
    {
        const int missingId = 404;
        _repository.Setup(r => r.GetById(missingId, false)).ReturnsAsync((TaskItem?)null);

        var ex = await Assert.ThrowsAsync<TaskNotFoundException>(() => _service.ApproveTaskAsync(missingId));

        Assert.Equal(missingId, ex.TaskId);
        Assert.Equal($"Task {missingId} was not found.", ex.Message);

        _repository.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Never);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task ApproveTaskAsync_PendingTask_SavesExactlyOnceAndNothingElse()
    {
        var task = PendingTask(7);
        _repository.Setup(r => r.GetById(task.Id, false)).ReturnsAsync(task);
        _repository.Setup(r => r.Update(task));
        _repository.Setup(r => r.SaveChangesAsync()).ReturnsAsync(1);

        await _service.ApproveTaskAsync(task.Id);

        _repository.Verify(r => r.SaveChangesAsync(), Times.Exactly(1));

        // Nothing was touched beyond the read, the update and that single save.
        _repository.Verify(r => r.GetById(task.Id, false), Times.Once);
        _repository.Verify(r => r.Update(task), Times.Once);
        _repository.VerifyNoOtherCalls();
    }
}
