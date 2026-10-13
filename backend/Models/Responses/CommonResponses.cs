namespace Models.Responses;

public class ApiResult<T> : BaseResponse
{
    public T? Data { get; set; }

    public static ApiResult<T> Ok(T data, string? message = null) =>
        new() { Data = data, Message = message };

    public static ApiResult<T> Fail(string message) =>
        new() { Success = false, Message = message };
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
