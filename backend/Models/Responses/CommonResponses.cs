namespace Models.Responses;

public class ApiResult<T>
{
    public bool Success { get; set; } = true;
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ApiResult<T> Ok(T data, string? message = null) =>
        new() { Data = data, Message = message };

    public static ApiResult<T> Fail(string message) =>
        new() { Success = false, Message = message };
}

public class CoursePublicDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string Level { get; set; } = string.Empty;
    public int LessonCount { get; set; }
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
