using Models.Requests.Course;
using Models.Responses;
using Models.Responses.Course;
using Models.Responses.Lesson;
using Business.Repositories;

namespace Business.Services.Course;

public class CourseGetListService
{
    private readonly ICourseRepository _courses;

    public CourseGetListService(ICourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<ApiResult<List<CourseGetListResponse>>> GetListAsync(
        CourseGetListRequest req,
        bool publishedOnly,
        Guid? lecturerId,
        CancellationToken ct = default)
    {
        var list = await _courses.GetList(req.Keyword, publishedOnly, lecturerId, ct);
        return ApiResult<List<CourseGetListResponse>>.Ok(list.Select(Map).ToList());
    }

    private static CourseGetListResponse Map(Models.Entities.Course course)
    {
        var lessons = MapLessons(course);
        return new CourseGetListResponse
        {
            Id = course.Id,
            Code = course.Code,
            Title = course.Title,
            Summary = course.Summary,
            Description = course.Summary,
            Level = course.Level,
            LessonCount = lessons.Count,
            Status = course.Status,
            IsPublished = course.IsPublished,
            LecturerId = course.LecturerId,
            Lessons = lessons,
        };
    }

    private static List<LessonCreateResponse> MapLessons(Models.Entities.Course course) =>
        course.Lessons.Select(x => new LessonCreateResponse
        {
            Id = x.Id,
            CourseId = x.CourseId,
            Title = x.Title,
            SortOrder = x.SortOrder,
            VideoPath = x.VideoPath,
            VideoUrl = x.VideoUrl,
        }).ToList();
}
