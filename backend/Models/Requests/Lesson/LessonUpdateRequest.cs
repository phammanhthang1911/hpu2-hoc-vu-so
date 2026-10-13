namespace Models.Requests.Lesson;

public class LessonUpdateRequest
{
    public Guid? Id { get; set; }
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public string? VideoPath { get; set; }
    public string? VideoUrl { get; set; }
}
