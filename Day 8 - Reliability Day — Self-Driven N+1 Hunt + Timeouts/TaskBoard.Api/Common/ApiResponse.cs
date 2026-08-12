namespace TaskBoard.Api.Common;

public enum ResponseStatus
{
    Success,
    Created,
    NoContent,
    NotFound,
    BadRequest,
    Conflict,
    ServiceUnavailable,
    Error
}

public class ApiResponse
{
    public bool Success { get; init; }
    public ResponseStatus Status { get; init; }
    public string? Message { get; init; }
    public IEnumerable<string>? Errors { get; init; }

    public static ApiResponse NoContent(string? message = null) =>
        new() { Success = true, Status = ResponseStatus.NoContent, Message = message };

    public static ApiResponse NotFound(string? message = null) =>
        new() { Success = false, Status = ResponseStatus.NotFound, Message = message ?? "Resource not found." };

    public static ApiResponse BadRequest(string? message = null, IEnumerable<string>? errors = null) =>
        new() { Success = false, Status = ResponseStatus.BadRequest, Message = message ?? "Invalid request.", Errors = errors };

    public static ApiResponse Conflict(string? message = null) =>
        new() { Success = false, Status = ResponseStatus.Conflict, Message = message ?? "Conflict." };

    public static ApiResponse ServiceUnavailable(string? message = null) =>
        new() { Success = false, Status = ResponseStatus.ServiceUnavailable, Message = message ?? "Service temporarily unavailable." };

    public static ApiResponse Error(string? message = null) =>
        new() { Success = false, Status = ResponseStatus.Error, Message = message ?? "An unexpected error occurred." };
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; init; }

    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new() { Success = true, Status = ResponseStatus.Success, Data = data, Message = message };

    public static ApiResponse<T> Created(T data, string? message = null) =>
        new() { Success = true, Status = ResponseStatus.Created, Data = data, Message = message };

    public new static ApiResponse<T> NotFound(string? message = null) =>
        new() { Success = false, Status = ResponseStatus.NotFound, Message = message ?? "Resource not found." };

    public new static ApiResponse<T> BadRequest(string? message = null, IEnumerable<string>? errors = null) =>
        new() { Success = false, Status = ResponseStatus.BadRequest, Message = message ?? "Invalid request.", Errors = errors };

    public new static ApiResponse<T> Conflict(string? message = null) =>
        new() { Success = false, Status = ResponseStatus.Conflict, Message = message ?? "Conflict." };

    /// <summary>
    /// Carries a partial/degraded payload alongside a 503 so callers still get whatever succeeded.
    /// </summary>
    public static ApiResponse<T> ServiceUnavailable(T? data, string? message = null) =>
        new() { Success = false, Status = ResponseStatus.ServiceUnavailable, Data = data, Message = message ?? "Service temporarily unavailable." };

    public new static ApiResponse<T> Error(string? message = null) =>
        new() { Success = false, Status = ResponseStatus.Error, Message = message ?? "An unexpected error occurred." };
}
