namespace PoultryMonitoringSystem.Core.DTOs.Auth;

public enum AuthError
{
    None,
    DuplicateEmail,
    Validation,
    InvalidCredentials,
    InvalidActivationCode
}

public class AuthResponseDto
{
    public bool Succeeded { get; set; }
    public AuthError Error { get; set; }
    public IReadOnlyList<string> Errors { get; set; } = [];
    public UserResponseDto? User { get; set; }
    public string? AccessToken { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }

    public static AuthResponseDto Success(
        UserResponseDto user, string? accessToken = null, DateTime? expiresAtUtc = null) =>
        new() { Succeeded = true, User = user, AccessToken = accessToken, ExpiresAtUtc = expiresAtUtc };

    public static AuthResponseDto Failure(AuthError error, params string[] errors) =>
        new() { Error = error, Errors = errors };
}