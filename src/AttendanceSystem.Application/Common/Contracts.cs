namespace AttendanceSystem.Application.Common;

public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }
    public IReadOnlyCollection<string>? Errors { get; init; }

    public static ApiResponse<T> Ok(T data, string message = "Success") => new() { Success = true, Message = message, Data = data };
    public static ApiResponse<T> Fail(string message, IReadOnlyCollection<string>? errors = null) => new() { Success = false, Message = message, Errors = errors };
}

public sealed record PagedResult<T>(IReadOnlyCollection<T> Items, int PageNumber, int PageSize, int TotalCount);

public sealed class QueryParameters
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public string SortBy { get; init; } = "CreatedAt";
    public bool Desc { get; init; }
}
