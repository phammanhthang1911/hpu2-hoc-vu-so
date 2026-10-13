namespace Models.Requests.Lesson;

public class LessonCreateRequest
{
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string? VideoPath { get; set; }
    public string? VideoUrl { get; set; }
}
