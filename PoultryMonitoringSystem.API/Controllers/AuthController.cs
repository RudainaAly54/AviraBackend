using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PoultryMonitoringSystem.Core.DTOs.Auth;
using PoultryMonitoringSystem.Core.Interfaces;
using PoultryMonitoringSystem.Infrastructure.Services;

namespace PoultryMonitoringSystem.API.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(IAuthService authService, RefreshTokenService refreshTokens) : ControllerBase
{
    private const string RefreshCookie = "refreshToken";

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginRequestDto request)
    {
        var result = await authService.LoginAsync(request);
        if (!result.Succeeded)
            return Problem(statusCode: 401, title: "Authentication failed", detail: result.Errors.FirstOrDefault());

        if (Request.Cookies[RefreshCookie] is { Length: > 0 } old)
            await refreshTokens.RevokeAsync(old);

        SetCookie(await refreshTokens.IssueAsync(result.User!.Id));
        return Ok(result);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    public async Task<ActionResult<AuthResponseDto>> Refresh()
    {
        var raw = Request.Cookies[RefreshCookie];
        var next = string.IsNullOrEmpty(raw) ? null : await refreshTokens.RotateAsync(raw);
        var session = next is null ? null : await authService.CreateSessionAsync(next.UserId);

        if (session is null)
        {
            if (next is not null)
                await refreshTokens.RevokeAllAsync(next.UserId);
            DeleteCookie();
            return Problem(statusCode: 401, title: "Session expired");
        }

        SetCookie(next!);
        return Ok(session);
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies[RefreshCookie] is { Length: > 0 } raw)
            await refreshTokens.RevokeAsync(raw);
        DeleteCookie();
        return NoContent();
    }

    [HttpPost("logout-all")]
    [Authorize]
    public async Task<IActionResult> LogoutAll()
    {
        if (UserId is not { } id) return Unauthorized();
        await refreshTokens.RevokeAllAsync(id);
        DeleteCookie();
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserResponseDto>> Me()
    {
        var user = UserId is { } id ? await authService.GetCurrentUserAsync(id) : null;
        return user is null ? Unauthorized() : Ok(user);
    }

    private string? UserId => User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

    private static CookieOptions Settings(DateTime? expires = null) => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.Strict,
        Path = "/api/auth",
        Expires = expires
    };

    private void SetCookie(IssuedRefreshToken t) =>
        Response.Cookies.Append(RefreshCookie, t.Token, Settings(t.ExpiresAt));

    private void DeleteCookie() => Response.Cookies.Delete(RefreshCookie, Settings());
}