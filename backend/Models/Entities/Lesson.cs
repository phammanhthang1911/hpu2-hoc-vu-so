namespace Models.Entities;

public class Lesson
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Objective { get; set; }
    public string? Content { get; set; }
    public string? Scenario { get; set; }
    public string? Practice { get; set; }
    public string? VideoPath { get; set; }
    public string? VideoUrl { get; set; }
    public int VideoRequiredPercent { get; set; } = 80;
    public string? SourceNote { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public int DurationMinutes { get; set; } = 5;
    public int SortOrder { get; set; }
    public string Status { get; set; } = "Published";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Course? Course { get; set; }
    public ICollection<QuizQuestion> Quizzes { get; set; } = new List<QuizQuestion>();
}
