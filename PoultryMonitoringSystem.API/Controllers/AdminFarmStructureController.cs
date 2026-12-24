using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoultryMonitoringSystem.Core.Constants;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Services;

namespace PoultryMonitoringSystem.API.Controllers;

[ApiController]
[Route("admin")]
[Authorize(Roles = RoleNames.Admin)]
public class AdminFarmStructureController(FarmStructureService service) : ControllerBase
{
    [HttpPost("farms")]
    public async Task<IActionResult> CreateFarm(FarmRequest r) => StatusCode(201, await service.CreateFarmAsync(r));

    [HttpGet("farms")]
    public async Task<IActionResult> GetFarms() => Ok(await service.GetFarmsAsync());

    [HttpGet("farms/{farmId:int}")]
    public async Task<IActionResult> GetFarm(int farmId) => Ok(await service.GetFarmAsync(farmId));

    [HttpPut("farms/{farmId:int}")]
    public async Task<IActionResult> UpdateFarm(int farmId, FarmRequest r) =>
        Ok(await service.UpdateFarmAsync(farmId, r));

    [HttpDelete("farms/{farmId:int}")]
    public async Task<IActionResult> DeleteFarm(int farmId)
    {
        await service.DeactivateFarmAsync(farmId);
        return NoContent();
    }

    [HttpPost("farms/{farmId:int}/houses")]
    public async Task<IActionResult> CreateHouse(int farmId, NodeRequest r) =>
        StatusCode(201, await service.CreateHouseAsync(farmId, r));

    [HttpGet("farms/{farmId:int}/houses")]
    public async Task<IActionResult> GetHouses(int farmId) => Ok(await service.GetHousesAsync(farmId));

    [HttpGet("houses/{houseId:int}")]
    public async Task<IActionResult> GetHouse(int houseId) => Ok(await service.GetHouseAsync(houseId));

    [HttpPut("houses/{houseId:int}")]
    public async Task<IActionResult> UpdateHouse(int houseId, NodeRequest r) =>
        Ok(await service.UpdateHouseAsync(houseId, r));

    [HttpDelete("houses/{houseId:int}")]
    public async Task<IActionResult> DeleteHouse(int houseId)
    {
        await service.DeactivateHouseAsync(houseId);
        return NoContent();
    }

    
}