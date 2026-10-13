using Business.Repositories;
using Models;
using Models.Responses;
using Models.Responses.User;

namespace Business.Services.User;

public class UserLockService
{
    private readonly IUserRepository _users;

    public UserLockService(IUserRepository users) => _users = users;

    public async Task<ApiResult<UserResponse>> LockAsync(Guid id, Guid adminId, CancellationToken ct = default)
    {
        if (id == adminId)
            return ApiResult<UserResponse>.Fail("Không thể khóa tài khoản đang đăng nhập.");

        var user = await _users.GetByIdAsync(id, ct);
        if (user is null) return ApiResult<UserResponse>.Fail("Không tìm thấy tài khoản.");
        if (user.Status != UserStatuses.Locked)
        {
            user.Status = UserStatuses.Locked;
            _users.Update(user);
            await _users.SaveChangesAsync(ct);
        }

        return ApiResult<UserResponse>.Ok(new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            DisplayName = user.DisplayName,
            UnitName = user.UnitName,
            Role = user.Role,
            Status = user.Status,
            CreatedAt = user.CreatedAt,
        }, "Đã khóa tài khoản.");
    }
}
