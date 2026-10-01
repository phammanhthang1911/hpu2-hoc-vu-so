using Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Requests;

namespace Api.Controllers;

[ApiController]
[Authorize]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly CourseService _courses;
    public CoursesController(CourseService courses) => _courses = courses;

    [AllowAnonymous]
    [HttpGet("public")]
    public async Task<IActionResult> Public(CancellationToken ct) =>
        Ok(await _courses.GetPublicAsync(ct));

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] CourseGetListRequest req, CancellationToken ct)
    {
        if (!IsStaff()) req.PublishedOnly = true;
        return Ok(await _courses.GetListAsync(req, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct)
    {
        var result = await _courses.GetAsync(id, publishedOnly: !IsStaff(), ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [Authorize(Roles = "Admin,Lecturer")]
    [HttpPost]
    public async Task<IActionResult> Upsert([FromBody] CourseUpsertRequest req, CancellationToken ct)
    {
        var result = await _courses.UpsertAsync(req, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await _courses.DeleteAsync(id, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [Authorize(Roles = "Admin,Lecturer")]
    [HttpPost("lessons")]
    public async Task<IActionResult> UpsertLesson([FromBody] LessonUpsertRequest req, CancellationToken ct)
    {
        var result = await _courses.UpsertLessonAsync(req, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin,Lecturer")]
    [HttpDelete("lessons/{id:guid}")]
    public async Task<IActionResult> DeleteLesson(Guid id, CancellationToken ct)
    {
        var result = await _courses.DeleteLessonAsync(id, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    private bool IsStaff() => User.IsInRole("Admin") || User.IsInRole("Lecturer");
}
