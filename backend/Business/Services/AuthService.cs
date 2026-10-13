using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Models;
using Models.Entities;
using Models.Requests;
using Models.Responses;
using Models.Responses.User;
using Business.Repositories;
using AppUser = Models.Entities.User;

namespace Business.Services;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public AuthService(IUserRepository users, IConfiguration config)
    {
        _users = users;
        _config = config;
    }

    public async Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var emailLogin = (request.Email ?? "").Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(emailLogin) || string.IsNullOrWhiteSpace(request.Password))
            return ApiResult<LoginResponse>.Fail("Email hoặc mật khẩu không đúng.");

        var user = await _users.GetByEmail(emailLogin, ct);
        if (user is null)
            return ApiResult<LoginResponse>.Fail("Email hoặc mật khẩu không đúng.");
        if (user.Status == "Locked")
            return ApiResult<LoginResponse>.Fail("Tài khoản đã bị khóa.");
        if (!string.Equals(user.Status, UserStatuses.Active, StringComparison.OrdinalIgnoreCase))
            return ApiResult<LoginResponse>.Fail("Email hoặc mật khẩu không đúng.");

        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verify == PasswordVerificationResult.Failed)
            return ApiResult<LoginResponse>.Fail("Email hoặc mật khẩu không đúng.");

        user.LastLoginAt = DateTime.UtcNow;
        _users.Update(user);
        await _users.SaveChangesAsync(ct);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(12);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims:
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.DisplayName),
                new Claim(ClaimTypes.Role, user.Role),
            ],
            expires: expires,
            signingCredentials: creds);

        return ApiResult<LoginResponse>.Ok(new LoginResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            DisplayName = user.DisplayName,
            Email = user.Email,
            Role = user.Role,
        });
    }

    public async Task<ApiResult<LoginResponse>> RegisterStudentAsync(RegisterStudentRequest req, CancellationToken ct = default)
    {
        var email = (req.Email ?? "").Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(req.Password))
            return ApiResult<LoginResponse>.Fail("Email và mật khẩu bắt buộc.");
        if (email.Length > 190 || !email.Contains('@') || email.Contains(' '))
            return ApiResult<LoginResponse>.Fail("Email không hợp lệ.");
        if (req.Password.Length < 6)
            return ApiResult<LoginResponse>.Fail("Mật khẩu tối thiểu 6 ký tự.");
        if (await _users.GetByEmail(email, ct) is not null)
            return ApiResult<LoginResponse>.Fail("Email đã tồn tại.");

        var user = new AppUser
        {
            Email = email,
            DisplayName = string.IsNullOrWhiteSpace(req.DisplayName) ? email : req.DisplayName.Trim(),
            UnitName = string.IsNullOrWhiteSpace(req.UnitName) ? null : req.UnitName.Trim(),
            Role = "Student",
            Status = "Active",
        };
        user.PasswordHash = _hasher.HashPassword(user, req.Password);
        await _users.AddAsync(user, ct);
        await _users.SaveChangesAsync(ct);
        return await LoginAsync(new LoginRequest { Email = email, Password = req.Password }, ct);
    }

    public async Task<ApiResult<List<UserResponse>>> LecturersAsync(CancellationToken ct = default)
    {
        var list = await _users.GetLecturers(ct);
        return ApiResult<List<UserResponse>>.Ok(list.Select(u => new UserResponse
        {
            Id = u.Id,
            Email = u.Email,
            DisplayName = u.DisplayName,
            UnitName = u.UnitName,
            Role = u.Role,
            Status = u.Status,
            CreatedAt = u.CreatedAt,
        }).ToList());
    }
}
