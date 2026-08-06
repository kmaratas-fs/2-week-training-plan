using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Repositories;

public class TaskItemRepository : BaseRepository<TaskItem, int>, ITaskItemRepository
{
    public TaskItemRepository(TaskBoardContext context) : base(context)
    {
    }

    public override IQueryable<TaskItem> GetQueryable() => DbSet.AsQueryable();

    public override async Task<TaskItem?> GetById(int id, bool includeRelated = false) => await DbSet.FindAsync(id);

    public override async Task<List<TaskItem>> GetAll(bool includeRelated = false) => await DbSet.ToListAsync();
}