using Business.Services.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Requests.User;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly UserGetListService _getList;
    private readonly UserCreateLecturerService _createLecturer;
    private readonly UserLockService _lock;

    public UsersController(
        UserGetListService getList,
        UserCreateLecturerService createLecturer,
        UserLockService lockService)
    {
        _getList = getList;
        _createLecturer = createLecturer;
        _lock = lockService;
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) =>
        Ok(await _getList.GetListAsync(ct));

    [HttpPost("lecturers")]
    public async Task<IActionResult> CreateLecturer([FromBody] UserCreateLecturerRequest request, CancellationToken ct)
    {
        var result = await _createLecturer.CreateAsync(request, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id:guid}/lock")]
    public async Task<IActionResult> Lock(Guid id, CancellationToken ct)
    {
        if (!Guid.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var adminId))
            return Unauthorized();
        var result = await _lock.LockAsync(id, adminId, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
