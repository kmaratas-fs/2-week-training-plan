using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskBoard.Api.Common;
using TaskBoard.Api.Controllers;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Models;
using TaskBoard.Api.Services;

namespace TaskBoard.Api.Tests.Unit.Controllers;


public class TaskItemsControllerPaginationTests
{
    private readonly Mock<ITaskItemService> _service = new(MockBehavior.Strict);
    private readonly TaskItemsController _controller;

    public TaskItemsControllerPaginationTests()
    {
        _controller = new TaskItemsController(_service.Object);
    }

    private static PaginatedApiResponse<TaskItemResponse> EmptyPage(int pageNumber = 1, int pageSize = 10, int totalCount = 0) =>
        PaginatedApiResponse<TaskItemResponse>.Ok([], pageNumber, pageSize, totalCount);


    [Fact]
    public async Task GetTaskItems_ReturnsOkWithTheServiceResponseIntact()
    {
        var expected = PaginatedApiResponse<TaskItemResponse>.Ok(
            [
                new TaskItemResponse(
                    1, 
                    "Task 1", 
                    null, 
                    TaskItemStatus.Todo, 
                    TaskItemPriority.Medium, 
                    null, 
                    DateTime.UtcNow, 
                    null
                )
            ],
            pageNumber: 2,
            pageSize: 10,
            totalCount: 15);

        _service
            .Setup(s => s.GetTaskItemsAsync(null, null, 2, 10))
            .ReturnsAsync(expected);

        var action = await _controller.GetTaskItems(null, null, 2, 10);

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var body = Assert.IsType<PaginatedApiResponse<TaskItemResponse>>(ok.Value);
        Assert.Same(expected, body);
        Assert.Equal(2, body.Pagination!.PageNumber);
        Assert.Equal(15, body.Pagination.TotalCount);
        Assert.Equal(2, body.Pagination.TotalPages);
    }

    [Fact]
    public async Task GetTaskItems_ReturnsOkForAnEmptyPageRatherThanNotFound()
    {
        _service
            .Setup(s => s.GetTaskItemsAsync(null, null, 99, 10))
            .ReturnsAsync(EmptyPage(99, 10, totalCount: 25));

        var action = await _controller.GetTaskItems(null, null, 99, 10);

        var ok = Assert.IsType<OkObjectResult>(action.Result);
        var body = Assert.IsType<PaginatedApiResponse<TaskItemResponse>>(ok.Value);
        Assert.Empty(body.Data!);
        Assert.Equal(25, body.Pagination!.TotalCount);
    }
    
    [Fact]
    public async Task GetTaskItems_ForwardsEveryQueryParameterUnchanged()
    {
        _service
            .Setup(s => s.GetTaskItemsAsync(TaskItemStatus.InProgress, TaskItemPriority.High, 3, 25))
            .ReturnsAsync(EmptyPage(3, 25));

        await _controller.GetTaskItems(TaskItemStatus.InProgress, TaskItemPriority.High, 3, 25);

        _service.Verify(
            s => s.GetTaskItemsAsync(TaskItemStatus.InProgress, TaskItemPriority.High, 3, 25),
            Times.Once);
        _service.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetTaskItems_ForwardsNullFiltersRatherThanSubstitutingDefaults()
    {
        _service
            .Setup(s => s.GetTaskItemsAsync(null, null, 1, 10))
            .ReturnsAsync(EmptyPage());

        await _controller.GetTaskItems(null, null, 1, 10);

        _service.Verify(s => s.GetTaskItemsAsync(null, null, 1, 10), Times.Once);
    }

    
}
