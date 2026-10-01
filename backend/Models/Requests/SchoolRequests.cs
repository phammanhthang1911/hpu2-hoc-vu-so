namespace Models.Requests;

public class CourseGetListRequest
{
    public string? Keyword { get; set; }
    public bool? PublishedOnly { get; set; }
}

public class CourseUpsertRequest
{
    public Guid? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? LecturerId { get; set; }
    public bool IsPublished { get; set; }
}

public class LessonUpsertRequest
{
    public Guid? Id { get; set; }
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string? VideoPath { get; set; }
    public string? VideoUrl { get; set; }
}

public class RegisterStudentRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? UnitName { get; set; }
}
