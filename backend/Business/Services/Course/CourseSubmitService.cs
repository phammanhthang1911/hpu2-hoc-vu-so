using Business.Repositories;
using Models;
using Models.Responses;
using Models.Responses.Course;

namespace Business.Services.Course;

public class CourseSubmitService
{
    private readonly ICourseRepository _courses;

    public CourseSubmitService(ICourseRepository courses) => _courses = courses;

    public async Task<ApiResult<CourseWorkflowResponse>> SubmitAsync(Guid id, Guid lecturerId, CancellationToken ct = default)
    {
        var course = await _courses.GetByIdAsync(id, ct);
        if (course is null) return ApiResult<CourseWorkflowResponse>.Fail("Không tìm thấy khóa học.");
        if (course.LecturerId != lecturerId)
            return ApiResult<CourseWorkflowResponse>.Fail("Bạn không có quyền quản lý khóa học này.");
        if (course.Status != PublishStatuses.Draft)
            return ApiResult<CourseWorkflowResponse>.Fail("Chỉ khóa học ở trạng thái nháp mới được gửi duyệt.");

        course.Status = PublishStatuses.Pending;
        _courses.Update(course);
        await _courses.SaveChangesAsync(ct);
        return ApiResult<CourseWorkflowResponse>.Ok(new CourseWorkflowResponse { Id = course.Id, Status = course.Status });
    }
}
