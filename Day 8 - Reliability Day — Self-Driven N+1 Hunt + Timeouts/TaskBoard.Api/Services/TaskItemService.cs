using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Common;
using TaskBoard.Api.Data.Repositories;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Extensions;
using TaskBoard.Api.Models;
using TaskBoard.Api.Repositories;

namespace TaskBoard.Api.Services;

public class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _repository;
    private readonly IUserRepository _userRepository;

    public TaskItemService(ITaskItemRepository repository, IUserRepository userRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
    }

    /// <summary>
    /// Self-driven N+1 hunt (not optimized)
    /// </summary>
    public async Task<ApiResponse<List<AllUsersTasks>>> FetchAllTasksofAllUsers()
    {
        try
        {
            List<AllUsersTasks> allUsersTasks = new List<AllUsersTasks>();

            var allTasks = await _repository.GetAll();

            foreach (var task in allTasks)
            {
                if (task.AssignedUserId is not null)
                {
                    var user = await _userRepository.GetById(task.AssignedUserId.Value);

                    if(user is not null)
                    {
                        var userTasks = allUsersTasks.FirstOrDefault(u => u.UserId == user.Id);

                        if (userTasks is null)
                        {
                            userTasks = new AllUsersTasks(user.Id, user.Name, new List<TaskItemResponse>());
                            allUsersTasks.Add(userTasks);
                        }

                        userTasks.Tasks.Add(task.ToResponse());
                    }
                }
            }

            return ApiResponse<List<AllUsersTasks>>.Ok(allUsersTasks);
        }
        catch (Exception ex)
        {
            return ApiResponse<List<AllUsersTasks>>.Error($"An error occurred while fetching tasks: {ex.Message}");
        }
    }

    /// <summary>
    /// Optimized version of FetchAllTasksofAllUsers
    /// </summary>
    public async Task<ApiResponse<List<AllUsersTasks>>> FetchAllTasksofAllUsersV2(CancellationToken cancellationToken = default)
    {
        const int userBatchSize = 500;
        const int taskBatchSize = 5000;

        try
        {
            var allUsersTasks = new List<AllUsersTasks>();
            var lastUserId = 0;

            while (true)
            {
                // fetch users first
                var usersBatch = await _userRepository.GetQueryable()
                    .AsNoTracking()
                    .Where(u => u.Id > lastUserId)
                    .OrderBy(u => u.Id)
                    .Take(userBatchSize)
                    .ToListAsync(cancellationToken);

                if (usersBatch.Count == 0) break;

                lastUserId = usersBatch[^1].Id;

                var userIds = usersBatch.Select(u => u.Id).ToList();
                var tasksByUser = usersBatch.ToDictionary(u => u.Id, _ => new List<TaskItemResponse>());

                var lastTaskId = 0;

                // fetch tasks in batches of users
                while (true)
                {
                    var tasksBatch = await _repository.GetQueryable()
                        .AsNoTracking()
                        .Where(t => t.AssignedUserId != null
                                 && userIds.Contains(t.AssignedUserId.Value)
                                 && t.Id > lastTaskId)
                        .OrderBy(t => t.Id)
                        .Take(taskBatchSize)
                        .ToListAsync(cancellationToken);

                    if (tasksBatch.Count == 0) break;
                    
                    // cursor technique, update lastTaskId to the last task's Id in the current batch
                    lastTaskId = tasksBatch[^1].Id; 

                    foreach (var task in tasksBatch)
                    {
                        tasksByUser[task.AssignedUserId!.Value].Add(task.ToResponse());
                    }
                }

                allUsersTasks.AddRange(usersBatch.Select(u =>
                    new AllUsersTasks(u.Id, u.Name, tasksByUser[u.Id])));
            }

            return ApiResponse<List<AllUsersTasks>>.Ok(allUsersTasks);
        }
        catch (Exception ex)
        {
            return ApiResponse<List<AllUsersTasks>>.Error($"An error occurred while fetching tasks: {ex.Message}");
        }
    }

}
