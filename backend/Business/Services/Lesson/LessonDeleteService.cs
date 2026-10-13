using Models.Requests.Lesson;
using Models.Responses;
using Business.Repositories;

namespace Business.Services.Lesson;

public class LessonDeleteService
{
    private readonly ILessonRepository _lessons;

    public LessonDeleteService(ILessonRepository lessons)
    {
        _lessons = lessons;
    }

    public async Task<ApiResult<bool>> DeleteAsync(LessonDeleteRequest req, CancellationToken ct = default)
    {
        var existing = await _lessons.GetByIdAsync(req.Id, ct);
        if (existing is null) return ApiResult<bool>.Fail("Không tìm thấy bài giảng.");
        _lessons.Remove(existing);
        await _lessons.SaveChangesAsync(ct);
        return ApiResult<bool>.Ok(true);
    }
}