namespace Models.Requests.Course;

public class CourseGetListRequest
{
    public string? Keyword { get; set; }
    public bool? PublishedOnly { get; set; }
}
