using Business.Repositories;
using Models;
using Models.Responses;
using Models.Responses.Course;

namespace Business.Services.Course;

public class CourseApproveService
{
    private readonly ICourseRepository _courses;

    public CourseApproveService(ICourseRepository courses) => _courses = courses;

    public async Task<ApiResult<CourseWorkflowResponse>> ApproveAsync(Guid id, CancellationToken ct = default)
    {
        var course = await _courses.GetByIdAsync(id, ct);
        if (course is null) return ApiResult<CourseWorkflowResponse>.Fail("Không tìm thấy khóa học.");
        if (course.Status != PublishStatuses.Pending)
            return ApiResult<CourseWorkflowResponse>.Fail("Chỉ khóa học đang chờ duyệt mới được duyệt.");

        course.Status = PublishStatuses.Published;
        course.UpdatedAt = DateTime.UtcNow;
        _courses.Update(course);
        await _courses.SaveChangesAsync(ct);
        return ApiResult<CourseWorkflowResponse>.Ok(new CourseWorkflowResponse { Id = course.Id, Status = course.Status });
    }
}
