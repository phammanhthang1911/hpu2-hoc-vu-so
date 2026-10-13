namespace Models.Entities;

public class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? Outcomes { get; set; }
    public int DurationMinutes { get; set; }
    public string Level { get; set; } = "Cơ bản";
    public string Audience { get; set; } = "all";
    public string Category { get; set; } = "skills";
    public string Tone { get; set; } = "red";
    public string? Label { get; set; }
    public string Status { get; set; } = PublishStatuses.Draft;
    public int SortOrder { get; set; }
    public Guid? LecturerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public bool IsPublished => Status == PublishStatuses.Published;

    public User? Lecturer { get; set; }
    public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public ICollection<CourseSource> Sources { get; set; } = new List<CourseSource>();
}
