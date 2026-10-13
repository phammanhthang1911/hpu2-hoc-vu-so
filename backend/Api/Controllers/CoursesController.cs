using Business.Services.Course;
using Business.Services.Lesson;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.Course;
using Models.Requests.Lesson;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly CourseGetPublicService _getPublic;
    private readonly CourseGetListService _getList;
    private readonly CourseGetDetailService _getDetail;
    private readonly CourseCreateService _create;
    private readonly CourseUpdateService _update;
    private readonly CourseDeleteService _delete;
    private readonly CourseSubmitService _submit;
    private readonly CourseApproveService _approve;
    private readonly CourseRejectService _reject;
    private readonly LessonCreateService _createLesson;
    private readonly LessonUpdateService _updateLesson;
    private readonly LessonDeleteService _deleteLesson;

    public CoursesController(
        CourseGetPublicService getPublic,
        CourseGetListService getList,
        CourseGetDetailService getDetail,
        CourseCreateService create,
        CourseUpdateService update,
        CourseDeleteService delete,
        CourseSubmitService submit,
        CourseApproveService approve,
        CourseRejectService reject,
        LessonCreateService createLesson,
        LessonUpdateService updateLesson,
        LessonDeleteService deleteLesson)
    {
        _getPublic = getPublic;
        _getList = getList;
        _getDetail = getDetail;
        _create = create;
        _update = update;
        _delete = delete;
        _submit = submit;
        _approve = approve;
        _reject = reject;
        _createLesson = createLesson;
        _updateLesson = updateLesson;
        _deleteLesson = deleteLesson;
    }

    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<IActionResult> Public(CancellationToken ct) =>
        Ok(await _getPublic.GetPublicAsync(ct));

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] CourseGetListRequest req, CancellationToken ct)
    {
        var isAdmin = User.IsInRole("Admin");
        var isLecturer = User.IsInRole("Lecturer");
        Guid? lecturerId = null;
        if (isLecturer)
        {
            if (!TryGetUserId(out var id)) return Unauthorized();
            lecturerId = id;
        }
        var publishedOnly = User.IsInRole("Student") || (!isAdmin && !isLecturer) || (isAdmin && req.PublishedOnly == true);
        return Ok(await _getList.GetListAsync(req, publishedOnly, lecturerId, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var isAdmin = User.IsInRole("Admin");
        var isLecturer = User.IsInRole("Lecturer");
        Guid? lecturerId = null;
        if (isLecturer)
        {
            if (!TryGetUserId(out var userId)) return Unauthorized();
            lecturerId = userId;
        }
        var result = await _getDetail.GetDetailAsync(
            new CourseGetDetailRequest { Id = id },
            publishedOnly: !isAdmin && !isLecturer,
            lecturerId,
            ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [Authorize(Roles = "Admin,Lecturer")]
    [HttpPost]
    public async Task<IActionResult> Upsert([FromBody] CourseUpdateRequest req, CancellationToken ct)
    {
        if (req.Id is null)
        {
            var created = await _create.CreateAsync(new CourseCreateRequest
            {
                Code = req.Code,
                Title = req.Title,
                Description = req.Description,
                LecturerId = req.LecturerId,
                IsPublished = req.IsPublished,
            }, User.IsInRole("Admin"), GetUserId(), ct);
            return created.Success ? Ok(created) : BadRequest(created);
        }

        var updated = await _update.UpdateAsync(req, User.IsInRole("Admin"), GetUserId(), ct);
        return updated.Success ? Ok(updated) : BadRequest(updated);
    }

    [Authorize(Roles = "Lecturer")]
    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> Submit(Guid id, CancellationToken ct)
    {
        if (!TryGetUserId(out var lecturerId)) return Unauthorized();
        var result = await _submit.SubmitAsync(id, lecturerId, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
    {
        var result = await _approve.ApproveAsync(id, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, CancellationToken ct)
    {
        var result = await _reject.RejectAsync(id, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _delete.DeleteAsync(new CourseDeleteRequest { Id = id }, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [Authorize(Roles = "Admin,Lecturer")]
    [HttpPost("lessons")]
    public async Task<IActionResult> UpsertLesson([FromBody] LessonUpdateRequest req, CancellationToken ct)
    {
        if (req.Id is null)
        {
            var created = await _createLesson.CreateAsync(new LessonCreateRequest
            {
                CourseId = req.CourseId,
                Title = req.Title,
                SortOrder = req.SortOrder,
                VideoPath = req.VideoPath,
                VideoUrl = req.VideoUrl,
            }, User.IsInRole("Admin"), GetUserId(), ct);
            return created.Success ? Ok(created) : BadRequest(created);
        }

        var updated = await _updateLesson.UpdateAsync(req, User.IsInRole("Admin"), GetUserId(), ct);
        return updated.Success ? Ok(updated) : BadRequest(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("lessons/{id:guid}")]
    public async Task<IActionResult> DeleteLesson(Guid id, CancellationToken ct)
    {
        var result = await _deleteLesson.DeleteAsync(new LessonDeleteRequest { Id = id }, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    private Guid? GetUserId() =>
        Guid.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;

    private bool TryGetUserId(out Guid id) =>
        Guid.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out id);
}
