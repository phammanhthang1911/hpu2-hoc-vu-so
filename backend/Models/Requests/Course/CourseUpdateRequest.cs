namespace Models.Requests.Course;

public class CourseUpdateRequest
{
    public Guid? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid? LecturerId { get; set; }
    public bool IsPublished { get; set; }
}
