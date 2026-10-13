using Models;
using Models.Requests.Course;
using Models.Responses;
using Models.Responses.Course;
using Models.Responses.Lesson;
using Business.Repositories;

namespace Business.Services.Course;

public class CourseGetDetailService
{
    private readonly ICourseRepository _courses;

    public CourseGetDetailService(ICourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<ApiResult<CourseGetDetailResponse>> GetDetailAsync(
        CourseGetDetailRequest req,
        bool publishedOnly,
        Guid? lecturerId,
        CancellationToken ct = default)
    {
        var course = await _courses.GetDetail(req.Id, ct);
        if (course is null) return ApiResult<CourseGetDetailResponse>.Fail("Không tìm thấy khóa học.");
        if (publishedOnly && course.Status != PublishStatuses.Published)
            return ApiResult<CourseGetDetailResponse>.Fail("Khóa học chưa mở.");
        if (lecturerId.HasValue && course.LecturerId != lecturerId)
            return ApiResult<CourseGetDetailResponse>.Fail("Bạn không có quyền xem khóa học này.");
        return ApiResult<CourseGetDetailResponse>.Ok(Map(course));
    }

    private static CourseGetDetailResponse Map(Models.Entities.Course course)
    {
        var lessons = MapLessons(course);
        return new CourseGetDetailResponse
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
