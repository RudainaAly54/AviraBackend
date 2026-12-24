using System.Security.Claims;

namespace PoultryMonitoringSystem.Core.Interfaces;

public interface IFarmAccessService
{
    Task<bool> CanAccessFarmAsync(ClaimsPrincipal user, int farmId);
}