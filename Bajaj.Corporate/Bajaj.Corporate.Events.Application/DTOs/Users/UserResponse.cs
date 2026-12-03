namespace Bajaj.Corporate.Events.Application.DTOs.Users;

public sealed class UserResponse
{
    public int UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public int RoleId { get; init; }
}
