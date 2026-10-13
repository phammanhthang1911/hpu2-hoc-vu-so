using Models.Requests.Lesson;
using Models.Responses;
using Models.Responses.Lesson;
using Business.Repositories;

namespace Business.Services.Lesson;

public class LessonCreateService
{
    private readonly ILessonRepository _lessons;
    private readonly ICourseRepository _courses;

    public LessonCreateService(ILessonRepository lessons, ICourseRepository courses)
    {
        _lessons = lessons;
        _courses = courses;
    }

    public async Task<ApiResult<LessonCreateResponse>> CreateAsync(
        LessonCreateRequest req,
        bool isAdmin,
        Guid? actorId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
            return ApiResult<LessonCreateResponse>.Fail("Tên bài giảng bắt buộc.");

        var course = await _courses.GetByIdAsync(req.CourseId, ct);
        if (course is null) return ApiResult<LessonCreateResponse>.Fail("Không tìm thấy khóa học.");
        if (!isAdmin && (actorId is null || course.LecturerId != actorId))
            return ApiResult<LessonCreateResponse>.Fail("Bạn không có quyền quản lý khóa học này.");
        if (!isAdmin)
        {
            course.Status = Models.PublishStatuses.Draft;
            _courses.Update(course);
        }

        var lesson = new Models.Entities.Lesson
        {
            CourseId = req.CourseId,
            Title = req.Title.Trim(),
            SortOrder = req.SortOrder,
            VideoPath = req.VideoPath,
            VideoUrl = req.VideoUrl,
        };
        await _lessons.AddAsync(lesson, ct);
        await _lessons.SaveChangesAsync(ct);
        return ApiResult<LessonCreateResponse>.Ok(new LessonCreateResponse
        {
            Id = lesson.Id,
            CourseId = lesson.CourseId,
            Title = lesson.Title,
            SortOrder = lesson.SortOrder,
            VideoPath = lesson.VideoPath,
            VideoUrl = lesson.VideoUrl,
        }, "Đã thêm bài giảng.");
    }
}
