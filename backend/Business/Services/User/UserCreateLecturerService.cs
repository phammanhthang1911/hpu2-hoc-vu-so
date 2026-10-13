using System.Text.RegularExpressions;
using Business.Repositories;
using Microsoft.AspNetCore.Identity;
using Models;
using Models.Entities;
using Models.Requests.User;
using Models.Responses;
using Models.Responses.User;
using AppUser = Models.Entities.User;

namespace Business.Services.User;

public class UserCreateLecturerService
{
    private readonly IUserRepository _users;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public UserCreateLecturerService(IUserRepository users) => _users = users;

    public async Task<ApiResult<UserResponse>> CreateAsync(UserCreateLecturerRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Email))
            return ApiResult<UserResponse>.Fail("Email bắt buộc.");
        if (string.IsNullOrWhiteSpace(req.Password))
            return ApiResult<UserResponse>.Fail("Mật khẩu bắt buộc.");

        var email = req.Email.Trim().ToLowerInvariant();
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || email.Length > 190)
            return ApiResult<UserResponse>.Fail("Email không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.DisplayName))
            return ApiResult<UserResponse>.Fail("Họ tên bắt buộc.");
        if (req.DisplayName.Trim().Length > 150)
            return ApiResult<UserResponse>.Fail("Họ tên tối đa 150 ký tự.");
        if (!string.IsNullOrWhiteSpace(req.UnitName) && req.UnitName.Trim().Length > 190)
            return ApiResult<UserResponse>.Fail("Đơn vị tối đa 190 ký tự.");
        if (req.Password.Length < 8)
            return ApiResult<UserResponse>.Fail("Mật khẩu tối thiểu 8 ký tự.");
        if (await _users.GetByEmail(email, ct) is not null)
            return ApiResult<UserResponse>.Fail("Email đã tồn tại.");

        var user = new AppUser
        {
            Email = email,
            DisplayName = req.DisplayName.Trim(),
            UnitName = string.IsNullOrWhiteSpace(req.UnitName) ? null : req.UnitName.Trim(),
            Role = Roles.Lecturer,
            Status = UserStatuses.Active,
        };
        user.PasswordHash = _hasher.HashPassword(user, req.Password);
        await _users.AddAsync(user, ct);
        await _users.SaveChangesAsync(ct);

        return ApiResult<UserResponse>.Ok(new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            UnitName = user.UnitName,
            Role = user.Role,
            Status = user.Status,
            CreatedAt = user.CreatedAt,
        }, "Đã tạo tài khoản giảng viên.");
    }
}
