namespace Models.Entities;

public class LearningPath
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Slug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? LegalBasis { get; set; }
    public string Status { get; set; } = "Published";
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<LearningPathCourse> Courses { get; set; } = new List<LearningPathCourse>();
}

public class LearningPathCourse
{
    public Guid PathId { get; set; }
    public Guid CourseId { get; set; }
    public int SortOrder { get; set; }

    public LearningPath? Path { get; set; }
    public Course? Course { get; set; }
}

public class CompetencyDomain
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string DomainCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CourseCompetency
{
    public Guid CourseId { get; set; }
    public Guid DomainId { get; set; }
    public Course? Course { get; set; }
    public CompetencyDomain? Domain { get; set; }
}
