using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Models;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public class ReadingQueryService(PoultryMonitoringDBContext db)
{
    public async Task<ReadingPageDto> GetAsync(ReadingFilter f, List<int>? allowedFarms)
    {
        var end = f.To?.UtcDateTime ?? DateTime.UtcNow;
        var start = f.From?.UtcDateTime ?? end.AddDays(-1);
        var page = Math.Max(f.Page ?? 1, 1);
        var size = Math.Clamp(f.PageSize ?? 100, 1, 1000);

        var query =
            from x in db.SensorData.AsNoTracking()
            from s in db.Sensors
            where x.SensorId == s.SensorId && x.RecordedAt >= start && x.RecordedAt < end
            select new
            {
                x.SensorDataId,
                s.SensorId,
                s.SensorType,
                x.RecordedAt,
                x.Temperature,
                x.Humidity,
                x.Device.HouseId,
                x.Device.House.FarmId
            };

        if (allowedFarms is not null) query = query.Where(r => allowedFarms.Contains(r.FarmId));
        if (f.FarmId is not null) query = query.Where(r => r.FarmId == f.FarmId);
        if (f.SensorId is not null) query = query.Where(r => r.SensorId == f.SensorId);

        var total = await query.CountAsync();
        var rows = await query.OrderBy(r => r.RecordedAt).ThenBy(r => r.SensorDataId)
            .Skip((page - 1) * size).Take(size).ToListAsync();

        var thresholds = await ThresholdsAsync();
        var items = new List<ReadingDto>();
        foreach (var r in rows)
        {
            var time = DateTime.SpecifyKind(r.RecordedAt, DateTimeKind.Utc);
            void Add(string parameter, decimal? value, string unit)
            {
                if (value is null) return;
                items.Add(new ReadingDto(r.SensorDataId, r.SensorId, r.FarmId, r.HouseId, r.SensorType,
                    time, parameter, value.Value, unit,
                    Status(thresholds, parameter, value, r.FarmId, r.HouseId)));
            }
            Add("Temperature", r.Temperature, "degC");
            Add("Humidity", r.Humidity, "%RH");
        }
        return new ReadingPageDto(page, size, total, items);
    }

    public async Task<object> EvaluateAsync(int deviceId, SensorReadingRequest r)
    {
        var d = await db.Devices.Where(x => x.DeviceId == deviceId)
            .Select(x => new { x.HouseId, x.House.FarmId }).SingleAsync();
        var thresholds = await ThresholdsAsync();
        return new
        {
            temperatureStatus = Status(thresholds, "Temperature", r.Temperature, d.FarmId, d.HouseId),
            humidityStatus = Status(thresholds, "Humidity", r.Humidity, d.FarmId, d.HouseId)
        };
    }

    private Task<List<AlertThresholdConfiguration>> ThresholdsAsync() =>
        db.AlertThresholdConfigurations.AsNoTracking().Where(t => t.IsEnabled == true).ToListAsync();

    private static string Status(List<AlertThresholdConfiguration> all, string parameter,
        decimal? value, int farmId, int houseId)
    {
        if (value is null) return "unknown";
        var list = all.Where(t => t.ParameterName.Equals(parameter, StringComparison.OrdinalIgnoreCase))
            .ToList();
        // Most specific scope wins: house, then farm, then global.
        var scope = list.Where(x => x.HouseId == houseId).ToList();
        if (scope.Count == 0) scope = list.Where(x => x.HouseId == null && x.FarmId == farmId).ToList();
        if (scope.Count == 0) scope = list.Where(x => x.HouseId == null && x.FarmId == null).ToList();
        if (scope.Count == 0) return "unknown";

        // A parameter may have an "Above" row and a "Below" row.
        bool Reached(AlertThresholdConfiguration t, decimal limit) =>
            t.Direction == "Above" ? value >= limit : value <= limit;

        // Temperature reports which side was crossed: cold, normal or hot.
        if (parameter == "Temperature")
        {
            var hit = scope.FirstOrDefault(t => Reached(t, t.WarningValue));
            if (hit is null) return "normal";
            return hit.Direction == "Above" ? "hot" : "cold";
        }

        if (scope.Any(t => Reached(t, t.CriticalValue))) return "critical";
        if (scope.Any(t => Reached(t, t.WarningValue))) return "warning";
        return "normal";
    }
}