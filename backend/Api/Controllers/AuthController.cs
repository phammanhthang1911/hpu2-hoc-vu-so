using Business.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Requests;

namespace Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth) => _auth = auth;

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await _auth.LoginAsync(request, ct);
        return result.Success ? Ok(result) : Unauthorized(result);
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterStudentRequest request, CancellationToken ct)
    {
        var result = await _auth.RegisterStudentAsync(request, ct);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [Authorize(Roles = "Admin,Lecturer")]
    [HttpGet("lecturers")]
    public async Task<IActionResult> Lecturers(CancellationToken ct) =>
        Ok(await _auth.LecturersAsync(ct));

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        id = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
        email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
        name = User.Identity?.Name,
        role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
    });
}
