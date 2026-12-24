using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoultryMonitoringSystem.API.Infrastructure;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Services;

namespace PoultryMonitoringSystem.API.Controllers;

[ApiController]
[Route("iot")]
[Authorize(AuthenticationSchemes = DeviceKeyAuthenticationHandler.SchemeName)]
public class IotController : ControllerBase
{
    [HttpGet("me")]
    public IActionResult Me() => Ok(new { deviceId = int.Parse(User.FindFirst("deviceId")!.Value) });

    [HttpPost("readings")]
    public async Task<IActionResult> AddReading(SensorReadingRequest r,
    [FromServices] SensorReadingService readings,
    [FromServices] ReadingQueryService status)
    {
        var deviceId = int.Parse(User.FindFirst("deviceId")!.Value);
        var created = await readings.SaveAsync(deviceId, r);
        return StatusCode(created ? 201 : 200, await status.EvaluateAsync(deviceId, r));
    }
}