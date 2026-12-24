using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PoultryMonitoringSystem.Infrastructure.Models;
using PoultryMonitoringSystem.Infrastructure.Services;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace PoultryMonitoringSystem.API.Infrastructure;

public class DeviceKeyAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    PoultryMonitoringDBContext db)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "DeviceKey";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var code = Request.Headers["X-Device-Code"].ToString();
        var key = Request.Headers["X-Api-Key"].ToString();
        if (code.Length == 0 || key.Length == 0)
            return AuthenticateResult.NoResult();

        var device = await db.Devices.AsNoTracking()
            .Where(d => d.DeviceCode == code && d.DeviceType == DeviceService.Esp32 && d.IsActive
                        && d.House.IsActive && d.House.Farm.IsActive)
            .Select(d => new { d.DeviceId, d.ApiKeyHash })
            .SingleOrDefaultAsync();

        if (device?.ApiKeyHash is null || !CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(DeviceService.Hash(key)), Encoding.ASCII.GetBytes(device.ApiKeyHash)))
            return AuthenticateResult.Fail("Invalid device credentials.");

        var identity = new ClaimsIdentity([new Claim("deviceId", device.DeviceId.ToString())], SchemeName);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
    }
}