namespace TaskBoard.Api.Services;

public class TaskNotFoundException : Exception
{
    public TaskNotFoundException(int taskId)
        : base($"Task {taskId} was not found.")
    {
        TaskId = taskId;
    }

    public int TaskId { get; }
}
