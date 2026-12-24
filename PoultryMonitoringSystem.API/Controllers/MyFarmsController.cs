using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.Constants;
using PoultryMonitoringSystem.Infrastructure.Identity;
using PoultryMonitoringSystem.Infrastructure.Models;
using PoultryMonitoringSystem.Infrastructure.Services;

namespace PoultryMonitoringSystem.API.Controllers;

[ApiController]
[Route("my")]
[Authorize(Roles = RoleNames.FarmAdmin)]
public class MyFarmsController(
    PoultryMonitoringDBContext db,
    IdentityDbContext identityDb,
    DeviceService devices,
    SensorService sensors) : ControllerBase
{
    [HttpGet("farms")]
    public async Task<IActionResult> Farms()
    {
        var ids = await AllowedFarmIdsAsync();
        return Ok(await db.Farms.Where(f => ids.Contains(f.FarmId))
            .Select(f => new { f.FarmId, f.FarmCode, f.Name, f.Location })
            .ToListAsync());
    }

    [HttpGet("farms/{farmId:int}/devices")]
    public async Task<IActionResult> Devices(int farmId)
    {
        if (!(await AllowedFarmIdsAsync()).Contains(farmId)) return NotFound();
        return Ok(await devices.GetAllAsync(new(farmId, null, null, null)));
    }

    [HttpGet("devices/{deviceId:int}/sensors")]
    public async Task<IActionResult> Sensors(int deviceId)
    {
        var device = await devices.GetAsync(deviceId);
        if (!(await AllowedFarmIdsAsync()).Contains(device.FarmId)) return NotFound();
        return Ok(await sensors.GetByDeviceAsync(deviceId));
    }

    private async Task<List<int>> AllowedFarmIdsAsync()
    {
        var userId = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!await identityDb.Users.AnyAsync(u => u.Id == userId && u.IsActive))
            return [];

        return await db.FarmUsers
            .Where(f => f.UserId == userId && f.IsActive && f.Farm.IsActive)
            .Select(f => f.FarmId)
            .ToListAsync();
    }
}