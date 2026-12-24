using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.Constants;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Identity;
using PoultryMonitoringSystem.Infrastructure.Models;
using PoultryMonitoringSystem.Infrastructure.Services;

namespace PoultryMonitoringSystem.API.Controllers;

[ApiController]
[Route("iot")]
[Authorize(Roles = RoleNames.Admin + "," + RoleNames.FarmAdmin)]
public class ReadingsController(
    PoultryMonitoringDBContext db,
    IdentityDbContext identityDb,
    ReadingQueryService readings) : ControllerBase
{
    [HttpGet("readings")]
    public async Task<IActionResult> Get([FromQuery] ReadingFilter filter)
    {
        var userId = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!await identityDb.Users.AnyAsync(u => u.Id == userId && u.IsActive))
            return Forbid();

        List<int>? allowed = null;
        if (!User.IsInRole(RoleNames.Admin))
        {
            allowed = await db.FarmUsers
                .Where(f => f.UserId == userId && f.IsActive && f.Farm.IsActive)
                .Select(f => f.FarmId).ToListAsync();
            if (filter.FarmId is int id && !allowed.Contains(id)) return NotFound();
        }
        return Ok(await readings.GetAsync(filter, allowed));
    }
}