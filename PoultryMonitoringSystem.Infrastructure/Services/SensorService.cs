using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Models;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public class SensorService(PoultryMonitoringDBContext db)
{
    private const string TemperatureHumidity = "TemperatureHumidity";

    private static readonly Expression<Func<Sensor, SensorDto>> ToDto = s => new SensorDto(
        s.SensorId, s.DeviceId, s.SensorCode, s.SensorType, s.LocationDescription, s.IsActive);

    public async Task<List<SensorDto>> GetByDeviceAsync(int deviceId)
    {
        if (!await db.Devices.AnyAsync(d => d.DeviceId == deviceId))
            throw ApiException.NotFound("Device");
        return await db.Sensors.Where(s => s.DeviceId == deviceId).Select(ToDto).ToListAsync();
    }

    public async Task<SensorDto> GetAsync(int id) =>
        await db.Sensors.Where(s => s.SensorId == id).Select(ToDto).SingleOrDefaultAsync()
        ?? throw ApiException.NotFound("Sensor");

    public async Task<SensorDto> CreateAsync(int deviceId, CreateSensorRequest r)
    {
        if (r.SensorType != TemperatureHumidity)
            throw ApiException.BadRequest($"SensorType must be {TemperatureHumidity}.");
        await EnsureParentAsync(deviceId);

        string code;
        do code = DeviceService.NewCode("SEN-T", 4);
        while (await db.Sensors.AnyAsync(s => s.SensorCode == code));

        var sensor = new Sensor
        {
            DeviceId = deviceId,
            SensorCode = code,
            SensorType = r.SensorType,
            LocationDescription = r.LocationDescription,
            IsActive = true
        };
        db.Sensors.Add(sensor);
        await db.SaveChangesAsync();
        return await GetAsync(sensor.SensorId);
    }

    public async Task<SensorDto> UpdateAsync(int id, UpdateSensorRequest r)
    {
        var sensor = await FindAsync(id);
        sensor.LocationDescription = r.LocationDescription;
        await db.SaveChangesAsync();
        return await GetAsync(id);
    }

    public async Task SetStatusAsync(int id, bool isActive)
    {
        var sensor = await FindAsync(id);
        if (isActive)
            await EnsureParentAsync(sensor.DeviceId);
        sensor.IsActive = isActive;
        await db.SaveChangesAsync();
    }

    private async Task<Sensor> FindAsync(int id) =>
        await db.Sensors.FindAsync(id) ?? throw ApiException.NotFound("Sensor");

    private async Task EnsureParentAsync(int deviceId)
    {
        var device = await db.Devices.FindAsync(deviceId) ?? throw ApiException.NotFound("Device");
        if (device.DeviceType != DeviceService.Esp32 || !device.IsActive)
            throw ApiException.BadRequest("Parent device must be an active ESP32.");
    }
}