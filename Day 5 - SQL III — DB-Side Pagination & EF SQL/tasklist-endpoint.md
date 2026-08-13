# Tasklist Endpoint

- Didn't push the database because it was too large after seeding from Day 4's script.

## Code

```csharp
// Paginated response wrapper which wraps ApiResponse<T> with pagination metadata
// ./TaskBoard.Api/Common/PaginatedApiResponse.cs

public class PaginatedApiResponse<T> : ApiResponse<IEnumerable<T>>
{
  public PaginationMeta? Pagination { get; init; }

  public static PaginatedApiResponse<T> Ok(IEnumerable<T> data, int pageNumber, int pageSize, int totalCount, string? message = null) =>
    new()
    {
      Success = true,
      Status = ResponseStatus.Success,
      Data = data,
      Message = message,
      Pagination = new PaginationMeta
      {
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalCount = totalCount
      }
    };
}
```

```csharp
// GET endpoint with pagination and filter query params
// ./TaskBoard.Api/Controllers/TaskItemsController.cs

[HttpGet]
public async Task<ActionResult<PaginatedApiResponse<TaskItemResponse>>> GetTaskItems(
  [FromQuery] int pageNumber = 1,
  [FromQuery] int pageSize = 10,
  [FromQuery] int? assignedUserId = null,
  [FromQuery] TaskItemStatus? status = null)
{
  _logger.LogInformation(
    "GetTaskItems: pageNumber={PageNumber}, pageSize={PageSize}, assignedUserId={AssignedUserId}, status={Status}",
    pageNumber, pageSize, assignedUserId, status);

  var stopwatch = Stopwatch.StartNew();

  var response = await _service.GetTaskItemsAsync(pageNumber, pageSize, assignedUserId, status);

  stopwatch.Stop();

  // Total request time. Per-query timings come from EF's Database.Command log.
  _logger.LogInformation("GetTaskItems completed in {ElapsedMilliseconds} ms", stopwatch.ElapsedMilliseconds);

  return AssertResponse(response);
}
```

```csharp
// DB-side pagination logic at Service Layer (EF Core translates Skip/Take to LIMIT/OFFSET)
// ./TaskBoard.Api/Services/TaskItemService.cs

public async Task<PaginatedApiResponse<TaskItemResponse>> GetTaskItemsAsync(
  int pageNumber,
  int pageSize,
  int? assignedUserId = null,
  TaskItemStatus? status = null)
{
  pageNumber = pageNumber < 1 ? 1 : pageNumber;
  pageSize = pageSize < 1 ? 10 : pageSize;

  var filtered = _repository.GetQueryable();

  // Filters are applied before the count so totalCount describes the filtered
  // set, and so the query has a WHERE clause the Day 4 indexes can serve.
  if (assignedUserId is int userId)
  {
    filtered = filtered.Where(t => t.AssignedUserId == userId);
  }

  if (status is TaskItemStatus statusValue)
  {
    filtered = filtered.Where(t => t.Status == statusValue);
  }

  var pageQuery = filtered
    .OrderBy(t => t.Id)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize);

  // ToQueryString() renders the SQL EF Core will send without executing it.
  _logger.LogInformation("Filtered query SQL:{NewLine}{Sql}", Environment.NewLine, filtered.ToQueryString());
  _logger.LogInformation("Pagination query SQL:{NewLine}{Sql}", Environment.NewLine, pageQuery.ToQueryString());

  var totalCount = await filtered.CountAsync();

  var items = await pageQuery.ToListAsync();

  return PaginatedApiResponse<TaskItemResponse>.Ok(
    items.Select(t => t.ToResponse()),
    pageNumber,
    pageSize,
    totalCount
  );
}
```

## Swagger Test
`GET /api/tasks?pageNumber=1&pageSize=1000`
![Swagger response showing pagination metadata and task data](./images/swagger-paginated-response.png)

Sample requests for every variant, including the filtered ones, are in [TaskBoard.Api.http](TaskBoard.Api/TaskBoard.Api.http).

## Findings
- Response confirms pagination metadata is correct: `totalCount` 1,200,010, `totalPages` 1201 (1,200,010 / 1000, rounded up).
- Pagination happens in the database, not in memory: `Skip`/`Take` translate to SQL `LIMIT`/`OFFSET`, so only the requested 1000 rows are pulled back, not the full 1.2M-row table.
- `CountAsync()` runs as its own `SELECT COUNT(*)` query, separate from the page fetch. It is the more expensive of the two — see [annotation-and-verification.md](annotation-and-verification.md).
- `OFFSET` is not free: SQLite still walks the skipped rows to find the starting point, so page 500 costs more than page 1 even though both return 1000 rows. Keyset pagination (`WHERE Id > @lastSeenId`) avoids this, at the cost of losing random page access.
