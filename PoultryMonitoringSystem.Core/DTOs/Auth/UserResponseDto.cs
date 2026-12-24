namespace PoultryMonitoringSystem.Core.DTOs.Auth;

public class UserResponseDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ProfileImage { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = [];
}