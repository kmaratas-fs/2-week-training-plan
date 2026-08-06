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
// GET endpoint with pagination query params
// ./TaskBoard.Api/Controllers/TaskItemsController.cs

[HttpGet]
public async Task<ActionResult<PaginatedApiResponse<TaskItemResponse>>> GetTaskItems(
  [FromQuery] int pageNumber = 1,
  [FromQuery] int pageSize = 10)
{
  var response = await _service.GetTaskItemsAsync(pageNumber, pageSize);
  return AssertResponse(response);
}
```

```csharp
// DB-side pagination logic at Service Layer (EF Core translates Skip/Take to LIMIT/OFSET)
// ./TaskBoard.Api/Services/TaskItemService.cs

public async Task<PaginatedApiResponse<TaskItemResponse>> GetTaskItemsAsync(
  int pageNumber,
  int pageSize)
{
  pageNumber = pageNumber < 1 ? 1 : pageNumber;
  pageSize = pageSize < 1 ? 10 : pageSize;

  var query = _repository.GetQueryable();

  var totalCount = await query.CountAsync();

  query = query
    .OrderBy(t => t.Id)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize);

  var items = await query.ToListAsync();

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
![alt text](./images/image-3.png)

## Findings
- Response confirms pagination metadata is correct: `totalCount` 1,200,010, `totalPages` 1201 (1,200,010 / 1000, rounded up).
- Pagination happens in the database, not in memory: `Skip`/`Take` translate to SQL `LIMIT`/`OFFSET`, so only the requested 1000 rows are pulled back, not the full 1.2M-row table.
- `CountAsync()` runs as its own `SELECT COUNT(*)` query, separate from the page fetch, this is the query that indexing sped up (see [anotation-and-verification.md](anotation-and-verification.md)).
