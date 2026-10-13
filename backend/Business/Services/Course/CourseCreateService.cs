using Models;
using Models.Requests.Course;
using Models.Responses;
using Models.Responses.Course;
using Models.Responses.Lesson;
using Business.Repositories;

namespace Business.Services.Course;

public class CourseCreateService
{
    private readonly ICourseRepository _courses;

    public CourseCreateService(ICourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<ApiResult<CourseCreateResponse>> CreateAsync(
        CourseCreateRequest req,
        bool isAdmin,
        Guid? actorId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Title))
            return ApiResult<CourseCreateResponse>.Fail("Mã và tên khóa học bắt buộc.");
        if (!isAdmin && actorId is null)
            return ApiResult<CourseCreateResponse>.Fail("Không xác định được tài khoản giảng viên.");

        var normalizedCode = req.Code.Trim();
        if (await _courses.GetByCode(normalizedCode, ct) is not null)
            return ApiResult<CourseCreateResponse>.Fail("Mã khóa học đã tồn tại.");

        var created = new Models.Entities.Course
        {
            Code = normalizedCode,
            Title = req.Title.Trim(),
            Slug = NormalizeSlug(normalizedCode),
            Summary = req.Description,
            LecturerId = isAdmin ? req.LecturerId : actorId,
            Status = isAdmin && req.IsPublished ? PublishStatuses.Published : PublishStatuses.Draft,
        };
        await _courses.AddAsync(created, ct);
        await _courses.SaveChangesAsync(ct);
        return ApiResult<CourseCreateResponse>.Ok(Map(created), "Đã tạo khóa học.");
    }

    private static CourseCreateResponse Map(Models.Entities.Course course)
    {
        var lessons = MapLessons(course);
        return new CourseCreateResponse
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

    private static string NormalizeSlug(string value)
    {
        var slug = value.Trim();
        if (string.IsNullOrWhiteSpace(slug)) return string.Empty;

        slug = slug.ToLowerInvariant();
        slug = slug.Replace(' ', '-');
        slug = System.Text.RegularExpressions.Regex.Replace(slug, "[^a-z0-9-]", "-");
        slug = System.Text.RegularExpressions.Regex.Replace(slug, "-+", "-");
        slug = slug.Trim('-');
        return slug;
    }
}
