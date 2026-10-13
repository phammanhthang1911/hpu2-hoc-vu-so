using Models.Responses.Lesson;

namespace Models.Responses.Course;

public class CourseGetDetailResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? Description { get; set; }
    public string Level { get; set; } = string.Empty;
    public int LessonCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public Guid? LecturerId { get; set; }
    public List<LessonCreateResponse> Lessons { get; set; } = new();
}
