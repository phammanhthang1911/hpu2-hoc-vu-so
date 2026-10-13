using Models.Requests.Course;
using Models.Responses;
using Business.Repositories;

namespace Business.Services.Course;

public class CourseDeleteService
{
    private readonly ICourseRepository _courses;

    public CourseDeleteService(ICourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<ApiResult<bool>> DeleteAsync(CourseDeleteRequest req, CancellationToken ct = default)
    {
        var existing = await _courses.GetByIdAsync(req.Id, ct);
        if (existing is null) return ApiResult<bool>.Fail("Không tìm thấy khóa học.");
        _courses.Remove(existing);
        await _courses.SaveChangesAsync(ct);
        return ApiResult<bool>.Ok(true);
    }
}
