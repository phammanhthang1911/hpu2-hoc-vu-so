using Business.Repositories;
using Models.Responses;
using Models.Responses.User;

namespace Business.Services.User;

public class UserGetListService
{
    private readonly IUserRepository _users;

    public UserGetListService(IUserRepository users) => _users = users;

    public async Task<ApiResult<List<UserResponse>>> GetListAsync(CancellationToken ct = default)
    {
        var users = await _users.GetList(ct);
        return ApiResult<List<UserResponse>>.Ok(users.Select(Map).ToList());
    }

    private static UserResponse Map(Models.Entities.User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        DisplayName = user.DisplayName,
        UnitName = user.UnitName,
        Role = user.Role,
        Status = user.Status,
        CreatedAt = user.CreatedAt,
    };
}
