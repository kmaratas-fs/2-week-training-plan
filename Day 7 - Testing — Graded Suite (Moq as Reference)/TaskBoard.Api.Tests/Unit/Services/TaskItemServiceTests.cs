using MockQueryable;
using Moq;
using TaskBoard.Api.Common;
using TaskBoard.Api.Dtos;
using TaskBoard.Api.Models;
using TaskBoard.Api.Repositories;
using TaskBoard.Api.Services;
using TaskBoard.Api.Tests.Factory.Services;

namespace TaskBoard.Api.Tests.Unit.Services;


public class TaskItemServicePaginationTests
{
    private readonly Mock<ITaskItemRepository> _repository = new(MockBehavior.Strict);

    private TaskItemService ServiceOver(List<TaskItem> tasks)
    {
        _repository.Setup(r => r.GetQueryable()).Returns(tasks.BuildMock());
        return new TaskItemService(_repository.Object);
    }

    private Task<PaginatedApiResponse<TaskItemResponse>> GetPage(
        List<TaskItem> tasks,
        int pageNumber,
        int pageSize,
        TaskItemStatus? status = null,
        TaskItemPriority? priority = null
    ) =>
        ServiceOver(tasks).GetTaskItemsAsync(status, priority, pageNumber, pageSize);

    private static string[] TitlesOf(PaginatedApiResponse<TaskItemResponse> response) =>
        response.Data!.Select(t => t.Title).ToArray();


    #region Page Tests
    [Fact]
    public async Task FirstPage_ReturnsNewestItemsInOrder()
    {
        var result = await GetPage(TaskItemFactory.Sequence(25), pageNumber: 1, pageSize: 10);

        Assert.Equal(
            new[] 
            { 
                "Task 25", 
                "Task 24", 
                "Task 23", 
                "Task 22", 
                "Task 21", 
                "Task 20", 
                "Task 19", 
                "Task 18", 
                "Task 17", 
                "Task 16" 
            },
            TitlesOf(result)
        );

        Assert.Equal(25, result.Pagination!.TotalCount);
        Assert.Equal(3, result.Pagination.TotalPages);
    }

    [Fact]
    public async Task MiddlePage_ReturnsTheCorrectSliceWithNoOverlap()
    {
        var page1 = await GetPage(TaskItemFactory.Sequence(25), pageNumber: 1, pageSize: 10);
        var page2 = await GetPage(TaskItemFactory.Sequence(25), pageNumber: 2, pageSize: 10);

        Assert.Equal(
            new[] 
            { 
                "Task 15", 
                "Task 14", 
                "Task 13", 
                "Task 12", 
                "Task 11", 
                "Task 10", 
                "Task 9", 
                "Task 8", 
                "Task 7", 
                "Task 6" 
            },
            TitlesOf(page2)
        );
        Assert.Empty(TitlesOf(page1).Intersect(TitlesOf(page2)));
    }

    [Fact]
    public async Task LastPage_WhenNotEvenlyDivisible_ReturnsTheRemainder()
    {
        var result = await GetPage(TaskItemFactory.Sequence(25), pageNumber: 3, pageSize: 10);

        Assert.Equal(new[] { "Task 5", "Task 4", "Task 3", "Task 2", "Task 1" }, TitlesOf(result));
        Assert.Equal(3, result.Pagination!.PageNumber);
        Assert.Equal(25, result.Pagination.TotalCount);
    }

    [Fact]
    public async Task LastPage_WhenEvenlyDivisible_IsFullAndIsTheFinalPage()
    {
        var result = await GetPage(TaskItemFactory.Sequence(20), pageNumber: 2, pageSize: 10);

        Assert.Equal(10, result.Data!.Count());
        Assert.Equal("Task 10", TitlesOf(result).First());
        Assert.Equal("Task 1", TitlesOf(result).Last());
        Assert.Equal(2, result.Pagination!.TotalPages);
    }

    [Fact]
    public async Task PageSizeLargerThanTotal_ReturnsEverythingOnASinglePage()
    {
        var result = await GetPage(TaskItemFactory.Sequence(7), pageNumber: 1, pageSize: 50);

        Assert.Equal(7, result.Data!.Count());
        Assert.Equal(1, result.Pagination!.TotalPages);
        Assert.Equal(7, result.Pagination.TotalCount);
    }

    [Fact]
    public async Task PageSizeOfOne_WalksItemsOneAtATime()
    {
        var page1 = await GetPage(TaskItemFactory.Sequence(3), pageNumber: 1, pageSize: 1);
        var page2 = await GetPage(TaskItemFactory.Sequence(3), pageNumber: 2, pageSize: 1);
        var page3 = await GetPage(TaskItemFactory.Sequence(3), pageNumber: 3, pageSize: 1);

        Assert.Equal("Task 3", Assert.Single(page1.Data!).Title);
        Assert.Equal("Task 2", Assert.Single(page2.Data!).Title);
        Assert.Equal("Task 1", Assert.Single(page3.Data!).Title);
        Assert.Equal(3, page1.Pagination!.TotalPages);
    }

    [Fact]
    public async Task PagingThroughEveryPage_YieldsEachItemExactlyOnce()
    {
        var seen = new List<string>();
        for (var page = 1; page <= 3; page++)
        {
            seen.AddRange(TitlesOf(await GetPage(TaskItemFactory.Sequence(23), page, pageSize: 10)));
        }

        Assert.Equal(23, seen.Count);
        Assert.Equal(23, seen.Distinct().Count());
    }

    #endregion

    #region Empty pages test

    [Fact]
    public async Task EmptyStore_ReturnsEmptyPageWithZeroedMetadata()
    {
        var result = await GetPage([], pageNumber: 1, pageSize: 10);

        Assert.True(result.Success);
        Assert.Empty(result.Data!);
        Assert.Equal(0, result.Pagination!.TotalCount);
        Assert.Equal(0, result.Pagination.TotalPages);
    }

    [Fact]
    public async Task PageBeyondTheLastPage_IsEmptyButStillReportsTheTotal()
    {
        var result = await GetPage(TaskItemFactory.Sequence(25), pageNumber: 4, pageSize: 10);

        Assert.True(result.Success);
        Assert.Empty(result.Data!);
        Assert.Equal(25, result.Pagination!.TotalCount);
        Assert.Equal(3, result.Pagination.TotalPages);
        Assert.Equal(4, result.Pagination.PageNumber);
    }

    [Fact]
    public async Task PageFarBeyondTheLastPage_IsEmptyRatherThanThrowing()
    {
        var result = await GetPage(TaskItemFactory.Sequence(5), pageNumber: 1_000, pageSize: 10);

        Assert.Empty(result.Data!);
        Assert.Equal(5, result.Pagination!.TotalCount);
    }

    [Fact]
    public async Task FilterMatchingNothing_ReturnsEmptyPageWithZeroTotal()
    {
        var result = await GetPage(
            TaskItemFactory.Sequence(5, status: TaskItemStatus.Todo),
            pageNumber: 1,
            pageSize: 10,
            status: TaskItemStatus.Done);

        Assert.Empty(result.Data!);
        Assert.Equal(0, result.Pagination!.TotalCount);
        Assert.Equal(0, result.Pagination.TotalPages);
    }

    #endregion

    #region Invalid page parameters test

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public async Task NonPositivePageNumber_IsCoercedToTheFirstPage(int pageNumber)
    {
        var result = await GetPage(TaskItemFactory.Sequence(15), pageNumber, pageSize: 10);

        Assert.Equal(1, result.Pagination!.PageNumber);
        Assert.Equal("Task 15", TitlesOf(result).First());
        Assert.Equal(10, result.Data!.Count());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(int.MinValue)]
    public async Task NonPositivePageSize_IsCoercedToTheDefaultOfTen(int pageSize)
    {
        var result = await GetPage(TaskItemFactory.Sequence(15), pageNumber: 1, pageSize: pageSize);

        Assert.Equal(10, result.Pagination!.PageSize);
        Assert.Equal(10, result.Data!.Count());
        Assert.Equal(2, result.Pagination.TotalPages);
    }

    [Fact]
    public async Task BothParametersInvalid_FallsBackToPageOneSizeTen()
    {
        var result = await GetPage(TaskItemFactory.Sequence(15), pageNumber: -3, pageSize: -3);

        Assert.Equal(1, result.Pagination!.PageNumber);
        Assert.Equal(10, result.Pagination.PageSize);
        Assert.Equal("Task 15", TitlesOf(result).First());
    }

    [Fact]
    public async Task CoercedParameters_AreEchoedBackInTheMetadata()
    {
        // The metadata reports what was actually used, not what was asked for.
        var result = await GetPage(TaskItemFactory.Sequence(3), pageNumber: 0, pageSize: 0);

        Assert.Equal(1, result.Pagination!.PageNumber);
        Assert.Equal(10, result.Pagination.PageSize);
    }

    [Fact]
    public async Task ExtremePageSize_OnTheFirstPage_ReturnsEverything()
    {
        var result = await GetPage(TaskItemFactory.Sequence(5), pageNumber: 1, pageSize: int.MaxValue);

        Assert.Equal(5, result.Data!.Count());
        Assert.Equal(1, result.Pagination!.TotalPages);
    }

    #endregion

    #region Page ordering stability tests
    [Fact]
    public async Task Results_AreOrderedNewestFirst()
    {
        var result = await GetPage(TaskItemFactory.Sequence(5), pageNumber: 1, pageSize: 5);

        var createdAt = result.Data!.Select(t => t.CreatedAt).ToArray();
        Assert.Equal(createdAt.OrderByDescending(d => d).ToArray(), createdAt);
    }

    [Fact]
    public async Task TiedCreatedAt_IsBrokenDeterministicallyByNewestId()
    {
        var result = await GetPage(TaskItemFactory.Tied(5), pageNumber: 1, pageSize: 5);

        Assert.Equal(
            new[] { "Tied 5", "Tied 4", "Tied 3", "Tied 2", "Tied 1" },
            TitlesOf(result));
    }

    [Fact]
    public async Task TiedCreatedAt_PagesWithoutDuplicatesOrGaps()
    {
        // Ordering on CreatedAt alone leaves tied rows in an order the store is free to
        // choose, which silently drops or repeats rows across page boundaries.
        var seen = new List<string>();
        for (var page = 1; page <= 3; page++)
        {
            seen.AddRange(TitlesOf(await GetPage(TaskItemFactory.Tied(6), page, pageSize: 2)));
        }

        Assert.Equal(6, seen.Distinct().Count());
        Assert.Equal(new[] { "Tied 6", "Tied 5", "Tied 4", "Tied 3", "Tied 2", "Tied 1" }, seen);
    }

    [Fact]
    public async Task RepeatingTheSameQuery_ReturnsTheSamePage()
    {
        var first = TitlesOf(await GetPage(TaskItemFactory.Tied(6), pageNumber: 2, pageSize: 2));
        var second = TitlesOf(await GetPage(TaskItemFactory.Tied(6), pageNumber: 2, pageSize: 2));

        Assert.Equal(first, second);
    }

    #endregion

    #region Page filters combined with pagination test
    [Fact]
    public async Task StatusFilter_PaginatesOnlyTheMatchingRows()
    {
        List<TaskItem> tasks =
        [
            .. TaskItemFactory.Sequence(6, status: TaskItemStatus.Todo),
            .. TaskItemFactory.Sequence(4, status: TaskItemStatus.Done, startId: 100)
        ];

        var result = await GetPage(tasks, pageNumber: 1, pageSize: 5, status: TaskItemStatus.Todo);

        Assert.Equal(5, result.Data!.Count());
        Assert.All(result.Data!, t => Assert.Equal(TaskItemStatus.Todo, t.Status));
        Assert.Equal(6, result.Pagination!.TotalCount);
        Assert.Equal(2, result.Pagination.TotalPages);
    }

    [Fact]
    public async Task StatusAndPriorityFilters_NarrowTheTotalCountTogether()
    {
        List<TaskItem> tasks =
        [
            .. TaskItemFactory.Sequence(3, TaskItemStatus.Todo, TaskItemPriority.High),
            .. TaskItemFactory.Sequence(4, TaskItemStatus.Todo, TaskItemPriority.Low, startId: 100),
            .. TaskItemFactory.Sequence(5, TaskItemStatus.Done, TaskItemPriority.High, startId: 200)
        ];

        var result = await GetPage(
            tasks,
            pageNumber: 1,
            pageSize: 10,
            status: TaskItemStatus.Todo,
            priority: TaskItemPriority.High);

        Assert.Equal(3, result.Pagination!.TotalCount);
        Assert.All(result.Data!, t =>
        {
            Assert.Equal(TaskItemStatus.Todo, t.Status);
            Assert.Equal(TaskItemPriority.High, t.Priority);
        });
    }

    [Fact]
    public async Task FilteredResults_KeepTheirOwnPageBoundaries()
    {
        List<TaskItem> tasks =
        [
            .. TaskItemFactory.Sequence(6, status: TaskItemStatus.Todo),
            .. TaskItemFactory.Sequence(4, status: TaskItemStatus.Done, startId: 100)
        ];

        var lastPage = await GetPage(tasks, pageNumber: 2, pageSize: 5, status: TaskItemStatus.Todo);

        Assert.Single(lastPage.Data!);
        Assert.Equal(TaskItemStatus.Todo, Assert.Single(lastPage.Data!).Status);
    }

    #endregion

}
