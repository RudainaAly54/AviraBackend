using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.Constants;
using PoultryMonitoringSystem.Core.Interfaces;
using PoultryMonitoringSystem.Infrastructure.Models;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public class FarmAccessService(PoultryMonitoringDBContext db) : IFarmAccessService
{
    public async Task<bool> CanAccessFarmAsync(ClaimsPrincipal user, int farmId)
    {
        if (user.Identity?.IsAuthenticated != true)
            return false;

        if (user.IsInRole(RoleNames.Admin))
            return true;

        var userId = user.FindFirst("sub")?.Value;

        if (userId is null || !user.IsInRole(RoleNames.FarmAdmin))
            return false;

        return await db.FarmUsers.AnyAsync(x =>
            x.UserId == userId && x.FarmId == farmId && x.IsActive);
    }
}