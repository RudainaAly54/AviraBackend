// PoultryMonitoringSystem.Infrastructure/Services/AuthService.cs  (استبدال)
using Microsoft.AspNetCore.Identity;
using PoultryMonitoringSystem.Core.DTOs.Auth;
using PoultryMonitoringSystem.Core.Interfaces;
using PoultryMonitoringSystem.Infrastructure.Identity;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    JwtTokenService tokenService) : IAuthService
{
    private const string InvalidLogin = "Invalid email or password.";

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null || !user.IsActive ||
            !(await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true)).Succeeded)
            return AuthResponseDto.Failure(AuthError.InvalidCredentials, InvalidLogin);

        return await BuildSessionAsync(user);
    }

    public async Task<AuthResponseDto?> CreateSessionAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user is null || !user.IsActive ? null : await BuildSessionAsync(user);
    }

    public async Task<UserResponseDto?> GetCurrentUserAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user is null || !user.IsActive ? null : await ToDtoAsync(user);
    }

    private async Task<AuthResponseDto> BuildSessionAsync(ApplicationUser user)
    {
        var dto = await ToDtoAsync(user);
        var (token, expiresAtUtc) = tokenService.Create(user, dto.Roles);
        return AuthResponseDto.Success(dto, token, expiresAtUtc);
    }

    private async Task<UserResponseDto> ToDtoAsync(ApplicationUser user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email ?? string.Empty,
        Roles = [.. await userManager.GetRolesAsync(user)]
    };
}