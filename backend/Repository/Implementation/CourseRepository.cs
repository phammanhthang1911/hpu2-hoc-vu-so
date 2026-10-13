using Microsoft.EntityFrameworkCore;
using Models;
using Models.Entities;
using Business.Repositories;

namespace Repository.Implementation;

public class CourseRepository : RepositoryBase<Course>, ICourseRepository
{
    public CourseRepository(AppDbContext db) : base(db) { }

    public async Task<List<Course>> GetList(string? keyword, bool publishedOnly, Guid? lecturerId, CancellationToken ct = default)
    {
        var query = WithLecturerAndLessons();
        if (publishedOnly)
            query = query.Where(x => x.Status == PublishStatuses.Published);
        if (lecturerId.HasValue)
            query = query.Where(x => x.LecturerId == lecturerId);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var kw = keyword.Trim();
            query = query.Where(x => x.Code.Contains(kw) || x.Title.Contains(kw));
        }

        var list = await query.OrderBy(x => x.Code).ToListAsync(ct);
        SortLessons(list);
        return list;
    }

    public async Task<List<Course>> GetPublished(CancellationToken ct = default)
    {
        var list = await WithLecturerAndLessons()
            .Where(x => x.Status == PublishStatuses.Published)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Title)
            .ToListAsync(ct);
        SortLessons(list);
        return list;
    }

    public async Task<Course?> GetDetail(Guid id, CancellationToken ct = default)
    {
        var course = await Db.Courses.AsNoTracking()
            .Include(x => x.Lessons)
            .ThenInclude(x => x.Quizzes)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (course is not null)
            course.Lessons = course.Lessons.OrderBy(x => x.SortOrder).ToList();
        return course;
    }

    public Task<Course?> GetByCode(string code, CancellationToken ct = default)
    {
        var normalized = (code ?? "").Trim().ToLower();
        if (normalized.Length == 0)
            return Task.FromResult<Course?>(null);

        return Db.Courses.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code.ToLower() == normalized, ct);
    }

    private IQueryable<Course> WithLecturerAndLessons() =>
        Db.Courses.AsNoTracking()
            .Include(x => x.Lecturer)
            .Include(x => x.Lessons);

    private static void SortLessons(IEnumerable<Course> courses)
    {
        foreach (var course in courses)
            course.Lessons = course.Lessons.OrderBy(x => x.SortOrder).ToList();
    }
}
