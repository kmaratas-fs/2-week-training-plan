using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Models;

namespace TaskBoard.Api.Services;

public interface ITaskItemService
{

    Task<ApiResponse<List<AllUsersTasks>>> FetchAllTasksofAllUsers();
    Task<ApiResponse<List<AllUsersTasks>>> FetchAllTasksofAllUsersV2(CancellationToken cancellationToken = default);

}
