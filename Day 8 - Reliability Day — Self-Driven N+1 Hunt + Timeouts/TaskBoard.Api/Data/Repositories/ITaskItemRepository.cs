using TaskBoard.Api.Models;

namespace TaskBoard.Api.Repositories;

public interface ITaskItemRepository : IBaseRepository<TaskItem, int>
{
}
