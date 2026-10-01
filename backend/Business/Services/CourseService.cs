using Microsoft.EntityFrameworkCore;
using Models;
using Models.Entities;
using Models.Requests;
using Models.Responses;
using Repository.Interfaces;

namespace Business.Services;

public class CourseService
{
    private readonly ICourseRepository _courses;
    private readonly ILessonRepository _lessons;

    public CourseService(ICourseRepository courses, ILessonRepository lessons)
    {
        _courses = courses;
        _lessons = lessons;
    }

    public async Task<ApiResult<List<Course>>> GetListAsync(CourseGetListRequest req, CancellationToken ct = default)
    {
        IQueryable<Course> q = _courses.Query().Include(x => x.Lecturer).Include(x => x.Lessons);
        if (req.PublishedOnly == true) q = q.Where(x => x.Status == PublishStatuses.Published);
        if (!string.IsNullOrWhiteSpace(req.Keyword))
        {
            var kw = req.Keyword.Trim();
            q = q.Where(x => x.Code.Contains(kw) || x.Title.Contains(kw));
        }
        var list = await q.AsNoTracking().OrderBy(x => x.Code).ToListAsync(ct);
        foreach (var course in list) HideSecrets(course, hideAnswers: false);
        return ApiResult<List<Course>>.Ok(list);
    }

    public async Task<ApiResult<List<CoursePublicDto>>> GetPublicAsync(CancellationToken ct = default)
    {
        var list = await _courses.Query()
            .Where(x => x.Status == PublishStatuses.Published)
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Title)
            .Select(x => new CoursePublicDto
            {
                Id = x.Id,
                Code = x.Code,
                Title = x.Title,
                Summary = x.Summary,
                Level = x.Level,
                LessonCount = x.Lessons.Count,
            })
            .ToListAsync(ct);
        return ApiResult<List<CoursePublicDto>>.Ok(list);
    }

    public async Task<ApiResult<Course>> GetAsync(Guid id, bool publishedOnly, CancellationToken ct = default)
    {
        var q = _courses.Query().AsNoTracking()
            .Include(x => x.Lecturer)
            .Include(x => x.Lessons).ThenInclude(l => l.Quizzes).ThenInclude(z => z.Options);
        var course = await q.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (course is null) return ApiResult<Course>.Fail("Không tìm thấy khóa học.");
        if (publishedOnly && course.Status != PublishStatuses.Published)
            return ApiResult<Course>.Fail("Khóa học chưa mở.");
        course.Lessons = course.Lessons.OrderBy(x => x.SortOrder).ToList();
        HideSecrets(course, hideAnswers: publishedOnly);
        return ApiResult<Course>.Ok(course);
    }

    public async Task<ApiResult<Course>> UpsertAsync(CourseUpsertRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Title))
            return ApiResult<Course>.Fail("Mã và tên khóa học bắt buộc.");

        var normalizedCode = req.Code.Trim();
        var slug = NormalizeSlug(normalizedCode);

        if (req.Id is Guid id)
        {
            var existing = await _courses.GetByIdAsync(id, ct);
            if (existing is null) return ApiResult<Course>.Fail("Không tìm thấy khóa học.");
            existing.Code = normalizedCode;
            existing.Title = req.Title.Trim();
            existing.Slug = slug;
            existing.Summary = req.Description;
            existing.LecturerId = req.LecturerId;
            existing.Status = req.IsPublished ? PublishStatuses.Published : PublishStatuses.Draft;
            existing.UpdatedAt = DateTime.UtcNow;
            _courses.Update(existing);
            await _courses.SaveChangesAsync(ct);
            return ApiResult<Course>.Ok(existing, "Đã lưu khóa học.");
        }

        var created = new Course
        {
            Code = normalizedCode,
            Title = req.Title.Trim(),
            Slug = slug,
            Summary = req.Description,
            LecturerId = req.LecturerId,
            Status = req.IsPublished ? PublishStatuses.Published : PublishStatuses.Draft,
        };
        await _courses.AddAsync(created, ct);
        await _courses.SaveChangesAsync(ct);
        return ApiResult<Course>.Ok(created, "Đã tạo khóa học.");
    }

    public async Task<ApiResult<bool>> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var existing = await _courses.GetByIdAsync(id, ct);
        if (existing is null) return ApiResult<bool>.Fail("Không tìm thấy khóa học.");
        _courses.Remove(existing);
        await _courses.SaveChangesAsync(ct);
        return ApiResult<bool>.Ok(true);
    }

    public async Task<ApiResult<Lesson>> UpsertLessonAsync(LessonUpsertRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Title))
            return ApiResult<Lesson>.Fail("Tên bài giảng bắt buộc.");

        if (req.Id is Guid id)
        {
            var existing = await _lessons.GetByIdAsync(id, ct);
            if (existing is null) return ApiResult<Lesson>.Fail("Không tìm thấy bài giảng.");
            existing.Title = req.Title.Trim();
            existing.SortOrder = req.SortOrder;
            existing.VideoPath = req.VideoPath;
            existing.VideoUrl = req.VideoUrl;
            _lessons.Update(existing);
            await _lessons.SaveChangesAsync(ct);
            return ApiResult<Lesson>.Ok(existing, "Đã lưu bài giảng.");
        }

        var lesson = new Lesson
        {
            CourseId = req.CourseId,
            Title = req.Title.Trim(),
            SortOrder = req.SortOrder,
            VideoPath = req.VideoPath,
            VideoUrl = req.VideoUrl,
        };
        await _lessons.AddAsync(lesson, ct);
        await _lessons.SaveChangesAsync(ct);
        return ApiResult<Lesson>.Ok(lesson, "Đã thêm bài giảng.");
    }

    public async Task<ApiResult<bool>> DeleteLessonAsync(Guid id, CancellationToken ct = default)
    {
        var existing = await _lessons.GetByIdAsync(id, ct);
        if (existing is null) return ApiResult<bool>.Fail("Không tìm thấy bài giảng.");
        _lessons.Remove(existing);
        await _lessons.SaveChangesAsync(ct);
        return ApiResult<bool>.Ok(true);
    }

    private static void HideSecrets(Course course, bool hideAnswers)
    {
        if (course.Lecturer is not null)
            course.Lecturer.PasswordHash = "";
        if (!hideAnswers) return;
        foreach (var lesson in course.Lessons)
            foreach (var quiz in lesson.Quizzes)
                foreach (var option in quiz.Options)
                    option.IsCorrect = false;
    }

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
