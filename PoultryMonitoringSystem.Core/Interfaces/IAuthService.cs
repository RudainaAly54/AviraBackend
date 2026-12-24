using PoultryMonitoringSystem.Core.DTOs.Auth;

namespace PoultryMonitoringSystem.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    Task<UserResponseDto?> GetCurrentUserAsync(string userId);
    Task<AuthResponseDto?> CreateSessionAsync(string userId);
}