namespace TaskBoard.Api.Common;

public class PaginationMeta
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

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
