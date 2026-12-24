using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Models;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public class DeviceService(PoultryMonitoringDBContext db)
{
    public const string Esp32 = "ESP32";
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    private static readonly Dictionary<string, string> Prefixes = new()
    {
        [Esp32] = "ESP",
        ["RGBCamera"] = "CAM",
        ["ThermalCamera"] = "THM",
        ["AINode"] = "AIN"
    };

    private static readonly Expression<Func<Device, DeviceDto>> ToDto = d => new DeviceDto(
        d.DeviceId, d.DeviceCode, d.DeviceName, d.DeviceType,
        d.HouseId, d.House.FarmId,
        d.Location, d.IsActive, d.ApiKeyHash != null);

    public static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    public static string NewCode(string prefix, int length) =>
        $"{prefix}{RandomNumberGenerator.GetString(Alphabet, length)}";

    public Task<List<DeviceDto>> GetAllAsync(DeviceFilter f)
    {
        var query = db.Devices.AsNoTracking();
        if (f.FarmId is not null) query = query.Where(d => d.House.FarmId == f.FarmId);
        if (f.HouseId is not null) query = query.Where(d => d.HouseId == f.HouseId);
        if (f.DeviceType is not null) query = query.Where(d => d.DeviceType == f.DeviceType);
        if (f.IsActive is not null) query = query.Where(d => d.IsActive == f.IsActive);
        return query.OrderBy(d => d.DeviceId).Select(ToDto).ToListAsync();
    }

    public async Task<DeviceDto> GetAsync(int id) =>
        await db.Devices.Where(d => d.DeviceId == id).Select(ToDto).SingleOrDefaultAsync()
        ?? throw ApiException.NotFound("Device");

    public async Task<DeviceProvisionedDto> CreateAsync(CreateDeviceRequest r)
    {
        if (!Prefixes.TryGetValue(r.DeviceType, out var prefix))
            throw ApiException.BadRequest($"DeviceType must be one of: {string.Join(", ", Prefixes.Keys)}.");
        await EnsureHouseAsync(r.HouseId);

        string code;
        do code = NewCode(prefix + "-", 5);
        while (await db.Devices.AnyAsync(d => d.DeviceCode == code));

        var apiKey = r.DeviceType == Esp32 ? NewApiKey() : null;
        var device = new Device
        {
            DeviceCode = code,
            DeviceName = r.DeviceName.Trim(),
            DeviceType = r.DeviceType,
            HouseId = r.HouseId,
            Location = r.Location,
            IsActive = true,
            Status = "offline",
            ApiKeyHash = apiKey is null ? null : Hash(apiKey)
        };
        db.Devices.Add(device);
        await db.SaveChangesAsync();

        return new DeviceProvisionedDto(await GetAsync(device.DeviceId), apiKey);
    }

    public async Task<DeviceDto> UpdateAsync(int id, UpdateDeviceRequest r)
    {
        var device = await FindAsync(id);
        if (device.HouseId != r.HouseId)
        {
            if (await db.SensorData.AnyAsync(x => x.DeviceId == id))
                throw ApiException.Conflict("Device has readings. Deactivate it and register a new one.");
            await EnsureHouseAsync(r.HouseId);
        }

        device.DeviceName = r.DeviceName.Trim();
        device.HouseId = r.HouseId;
        device.Location = r.Location;
        await db.SaveChangesAsync();
        return await GetAsync(id);
    }

    public async Task SetStatusAsync(int id, bool isActive)
    {
        var device = await FindAsync(id);
        if (isActive)
            await EnsureHouseAsync(device.HouseId);
        device.IsActive = isActive;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var device = await FindAsync(id);
        device.IsActive = false;
        device.ApiKeyHash = null;
        await db.SaveChangesAsync();
    }

    public async Task<DeviceProvisionedDto> RegenerateKeyAsync(int id)
    {
        var device = await FindAsync(id);
        if (device.DeviceType != Esp32 || !device.IsActive)
            throw ApiException.BadRequest("Only active ESP32 devices can have an API key.");

        device.DeviceCode ??= NewCode("ESP-", 5);
        var apiKey = NewApiKey();
        device.ApiKeyHash = Hash(apiKey);
        await db.SaveChangesAsync();
        return new DeviceProvisionedDto(await GetAsync(id), apiKey);
    }

    public async Task RevokeKeyAsync(int id)
    {
        var device = await FindAsync(id);
        device.ApiKeyHash = null;
        await db.SaveChangesAsync();
    }

    private static string NewApiKey() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

    private async Task<Device> FindAsync(int id) =>
        await db.Devices.FindAsync(id) ?? throw ApiException.NotFound("Device");

    private async Task EnsureHouseAsync(int houseId)
    {
        if (!await db.Houses.AnyAsync(h => h.HouseId == houseId && h.IsActive && h.Farm.IsActive))
            throw ApiException.BadRequest("House and farm must exist and be active.");
    }
}