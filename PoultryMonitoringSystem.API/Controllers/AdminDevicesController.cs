using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PoultryMonitoringSystem.Core.Constants;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Services;

namespace PoultryMonitoringSystem.API.Controllers;

[ApiController]
[Route("admin")]
[Authorize(Roles = RoleNames.Admin)]
public class AdminDevicesController(DeviceService devices, SensorService sensors) : ControllerBase
{
    [HttpPost("devices")]
    public async Task<IActionResult> Create(CreateDeviceRequest r) => StatusCode(201, await devices.CreateAsync(r));

    [HttpGet("devices")]
    public async Task<IActionResult> GetAll([FromQuery] DeviceFilter filter) =>
        Ok(await devices.GetAllAsync(filter));

    [HttpGet("farms/{farmId:int}/devices")]
    public async Task<IActionResult> ByFarm(int farmId) =>
    Ok(await devices.GetAllAsync(new(farmId, null, null, null)));

    [HttpGet("houses/{houseId:int}/devices")]
    public async Task<IActionResult> ByHouse(int houseId) =>
        Ok(await devices.GetAllAsync(new(null, houseId, null, null)));

    [HttpGet("devices/{deviceId:int}")]
    public async Task<IActionResult> Get(int deviceId) => Ok(await devices.GetAsync(deviceId));

    [HttpPut("devices/{deviceId:int}")]
    public async Task<IActionResult> Update(int deviceId, UpdateDeviceRequest r) =>
        Ok(await devices.UpdateAsync(deviceId, r));

    [HttpPut("devices/{deviceId:int}/status")]
    public async Task<IActionResult> SetStatus(int deviceId, StatusRequest r)
    {
        await devices.SetStatusAsync(deviceId, r.IsActive!.Value);
        return NoContent();
    }

    [HttpDelete("devices/{deviceId:int}")]
    public async Task<IActionResult> Delete(int deviceId)
    {
        await devices.DeleteAsync(deviceId);
        return NoContent();
    }

    [HttpPost("devices/{deviceId:int}/credentials")]
    public async Task<IActionResult> RegenerateKey(int deviceId) => Ok(await devices.RegenerateKeyAsync(deviceId));

    [HttpDelete("devices/{deviceId:int}/credentials")]
    public async Task<IActionResult> RevokeKey(int deviceId)
    {
        await devices.RevokeKeyAsync(deviceId);
        return NoContent();
    }

    [HttpPost("devices/{deviceId:int}/sensors")]
    public async Task<IActionResult> CreateSensor(int deviceId, CreateSensorRequest r) =>
        StatusCode(201, await sensors.CreateAsync(deviceId, r));

    [HttpGet("devices/{deviceId:int}/sensors")]
    public async Task<IActionResult> GetSensors(int deviceId) => Ok(await sensors.GetByDeviceAsync(deviceId));

    [HttpGet("sensors/{sensorId:int}")]
    public async Task<IActionResult> GetSensor(int sensorId) => Ok(await sensors.GetAsync(sensorId));

    [HttpPut("sensors/{sensorId:int}")]
    public async Task<IActionResult> UpdateSensor(int sensorId, UpdateSensorRequest r) =>
        Ok(await sensors.UpdateAsync(sensorId, r));

    [HttpPut("sensors/{sensorId:int}/status")]
    public async Task<IActionResult> SetSensorStatus(int sensorId, StatusRequest r)
    {
        await sensors.SetStatusAsync(sensorId, r.IsActive!.Value);
        return NoContent();
    }

    [HttpDelete("sensors/{sensorId:int}")]
    public async Task<IActionResult> DeleteSensor(int sensorId)
    {
        await sensors.SetStatusAsync(sensorId, false);
        return NoContent();
    }
}