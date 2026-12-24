using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Models;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public class SensorReadingService(PoultryMonitoringDBContext db)
{
    public async Task<bool> SaveAsync(int deviceId, SensorReadingRequest r)
    {
        if (r.Temperature is null && r.Humidity is null)
            throw ApiException.BadRequest("Temperature or Humidity is required.");

        if (!await db.Sensors.AnyAsync(s => s.SensorId == r.SensorId
                && s.DeviceId == deviceId && s.IsActive))
            throw ApiException.BadRequest("Sensor is not an active sensor of this device.");

        if (await db.SensorData.AnyAsync(x => x.SensorId == r.SensorId && x.MessageId == r.MessageId))
            return false;

        db.SensorData.Add(new SensorDatum
        {
            DeviceId = deviceId,
            SensorId = r.SensorId,
            MessageId = r.MessageId,
            Temperature = r.Temperature,
            Humidity = r.Humidity,
            DataQuality = r.Temperature is null || r.Humidity is null ? "incomplete" : "good",
            RecordedAt = DateTime.UtcNow
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return false;
        }
        return true;
    }
}