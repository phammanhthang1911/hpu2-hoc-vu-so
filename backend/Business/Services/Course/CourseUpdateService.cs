using Models;
using Models.Requests.Course;
using Models.Responses;
using Models.Responses.Course;
using Models.Responses.Lesson;
using Business.Repositories;

namespace Business.Services.Course;

public class CourseUpdateService
{
    private readonly ICourseRepository _courses;

    public CourseUpdateService(ICourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<ApiResult<CourseUpdateResponse>> UpdateAsync(
        CourseUpdateRequest req,
        bool isAdmin,
        Guid? actorId,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Title))
            return ApiResult<CourseUpdateResponse>.Fail("Mã và tên khóa học bắt buộc.");

        if (req.Id is not Guid id)
            return ApiResult<CourseUpdateResponse>.Fail("Không tìm thấy khóa học.");

        var existing = await _courses.GetByIdAsync(id, ct);
        if (existing is null) return ApiResult<CourseUpdateResponse>.Fail("Không tìm thấy khóa học.");
        if (!isAdmin && (actorId is null || existing.LecturerId != actorId))
            return ApiResult<CourseUpdateResponse>.Fail("Bạn không có quyền quản lý khóa học này.");

        var normalizedCode = req.Code.Trim();
        var duplicated = await _courses.GetByCode(normalizedCode, ct);
        if (duplicated is not null && duplicated.Id != existing.Id)
            return ApiResult<CourseUpdateResponse>.Fail("Mã khóa học đã tồn tại.");

        existing.Code = normalizedCode;
        existing.Title = req.Title.Trim();
        existing.Slug = NormalizeSlug(normalizedCode);
        existing.Summary = req.Description;
        if (isAdmin)
        {
            existing.LecturerId = req.LecturerId;
            existing.Status = req.IsPublished ? PublishStatuses.Published : PublishStatuses.Draft;
        }
        else
        {
            existing.Status = PublishStatuses.Draft;
        }
        existing.UpdatedAt = DateTime.UtcNow;
        _courses.Update(existing);
        await _courses.SaveChangesAsync(ct);
        return ApiResult<CourseUpdateResponse>.Ok(Map(existing), "Đã lưu khóa học.");
    }

    private static CourseUpdateResponse Map(Models.Entities.Course course)
    {
        var lessons = MapLessons(course);
        return new CourseUpdateResponse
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
