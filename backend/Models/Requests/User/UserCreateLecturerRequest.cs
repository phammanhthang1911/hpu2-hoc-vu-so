namespace Models.Requests.User;

public class UserCreateLecturerRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? UnitName { get; set; }
}
