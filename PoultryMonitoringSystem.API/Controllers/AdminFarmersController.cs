using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoultryMonitoringSystem.Core.Constants;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Services;

namespace PoultryMonitoringSystem.API.Controllers;

[ApiController]
[Route("admin/farmers")]
[Authorize(Roles = RoleNames.Admin)]
public class AdminFarmersController(FarmerService farmers) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateFarmerRequest request) =>
        StatusCode(201, await farmers.CreateAsync(request));

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await farmers.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id) => Ok(await farmers.GetAsync(id));

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateFarmerRequest request) =>
        Ok(await farmers.UpdateAsync(id, request));

    [HttpPut("{id}/status")]
    public async Task<IActionResult> SetStatus(string id, StatusRequest request)
    {
        await farmers.SetStatusAsync(id, request.IsActive!.Value);
        return NoContent();
    }
}