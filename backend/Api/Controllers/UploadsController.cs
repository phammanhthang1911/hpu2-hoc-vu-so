using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models.Responses;

namespace Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Lecturer")]
[Route("api/uploads")]
public class UploadsController : ControllerBase
{
    private readonly IWebHostEnvironment _env;
    public UploadsController(IWebHostEnvironment env) => _env = env;

    [HttpPost("video")]
    [RequestSizeLimit(500_000_000)]
    public async Task<IActionResult> Video(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest(ApiResult<string>.Fail("Chưa chọn file."));

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not ".mp4" and not ".webm" and not ".mov")
            return BadRequest(ApiResult<string>.Fail("Chỉ nhận mp4, webm, mov."));

        var dir = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "uploads", "videos");
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{ext}";
        var path = Path.Combine(dir, name);
        await using var stream = System.IO.File.Create(path);
        await file.CopyToAsync(stream, ct);

        var url = $"/uploads/videos/{name}";
        return Ok(ApiResult<string>.Ok(url, "Đã tải video."));
    }
}
