using Models.Requests.Lesson;
using Models.Responses;
using Models.Responses.Lesson;
using Business.Repositories;

namespace Business.Services.Lesson;

public class LessonUpdateService
{
    private readonly ILessonRepository _lessons;
    private readonly ICourseRepository _courses;

    public LessonUpdateService(ILessonRepository lessons, ICourseRepository courses)
    {
        _lessons = lessons;
        _courses = courses;
    }

    public async Task<ApiResult<LessonUpdateResponse>> UpdateAsync(
        LessonUpdateRequest req,
        bool isAdmin,
        Guid? actorId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
            return ApiResult<LessonUpdateResponse>.Fail("Tên bài giảng bắt buộc.");

        if (req.Id is not Guid id)
            return ApiResult<LessonUpdateResponse>.Fail("Không tìm thấy bài giảng.");

        var existing = await _lessons.GetByIdAsync(id, ct);
        if (existing is null) return ApiResult<LessonUpdateResponse>.Fail("Không tìm thấy bài giảng.");
        var course = await _courses.GetByIdAsync(existing.CourseId, ct);
        if (course is null) return ApiResult<LessonUpdateResponse>.Fail("Không tìm thấy khóa học.");
        if (!isAdmin && (actorId is null || course.LecturerId != actorId))
            return ApiResult<LessonUpdateResponse>.Fail("Bạn không có quyền quản lý khóa học này.");
        if (!isAdmin)
        {
            course.Status = Models.PublishStatuses.Draft;
            _courses.Update(course);
        }
        existing.Title = req.Title.Trim();
        existing.SortOrder = req.SortOrder;
        existing.VideoPath = req.VideoPath;
        existing.VideoUrl = req.VideoUrl;
        _lessons.Update(existing);
        await _lessons.SaveChangesAsync(ct);
        return ApiResult<LessonUpdateResponse>.Ok(new LessonUpdateResponse
        {
            Id = existing.Id,
            CourseId = existing.CourseId,
            Title = existing.Title,
            SortOrder = existing.SortOrder,
            VideoPath = existing.VideoPath,
            VideoUrl = existing.VideoUrl,
        }, "Đã lưu bài giảng.");
    }
}
