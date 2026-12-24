using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Models;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public class FarmStructureService(PoultryMonitoringDBContext db)
{
    private static readonly Expression<Func<Farm, FarmDto>> ToFarm = f =>
        new FarmDto(f.FarmId, f.FarmCode, f.Name, f.Address, f.Location, f.Description, f.IsActive);

    private static readonly Expression<Func<House, HouseDto>> ToHouse = h =>
        new HouseDto(h.HouseId, h.FarmId, h.Name, h.Location, h.Description, h.IsActive);

    

    // ---------- Farms ----------
    public Task<List<FarmDto>> GetFarmsAsync() => db.Farms.OrderBy(f => f.Name).Select(ToFarm).ToListAsync();

    public async Task<FarmDto> GetFarmAsync(int id) =>
        await db.Farms.Where(f => f.FarmId == id).Select(ToFarm).SingleOrDefaultAsync()
        ?? throw ApiException.NotFound("Farm");

    public async Task<FarmDto> CreateFarmAsync(FarmRequest r)
    {
        await EnsureCodeFreeAsync(r.FarmCode.Trim(), 0);

        var farm = new Farm { IsActive = true };
        Apply(farm, r);
        db.Farms.Add(farm);
        await db.SaveChangesAsync();

        return await GetFarmAsync(farm.FarmId);
    }

    public async Task<FarmDto> UpdateFarmAsync(int id, FarmRequest r)
    {
        var farm = await db.Farms.FindAsync(id) ?? throw ApiException.NotFound("Farm");
        await EnsureCodeFreeAsync(r.FarmCode.Trim(), id);
        Apply(farm, r);
        await db.SaveChangesAsync();
        return await GetFarmAsync(id);
    }

    public async Task DeactivateFarmAsync(int id)
    {
        var farm = await db.Farms.FindAsync(id) ?? throw ApiException.NotFound("Farm");
        farm.IsActive = false;
        await db.SaveChangesAsync();
    }

    // ---------- Houses ----------
    public async Task<List<HouseDto>> GetHousesAsync(int farmId)
    {
        await GetFarmAsync(farmId);
        return await db.Houses.Where(h => h.FarmId == farmId).Select(ToHouse).ToListAsync();
    }

    public async Task<HouseDto> GetHouseAsync(int id) =>
        await db.Houses.Where(h => h.HouseId == id).Select(ToHouse).SingleOrDefaultAsync()
        ?? throw ApiException.NotFound("House");

    public async Task<HouseDto> CreateHouseAsync(int farmId, NodeRequest r)
    {
        if (!await db.Farms.AnyAsync(f => f.FarmId == farmId && f.IsActive))
            throw ApiException.NotFound("Active farm");

        var house = new House
        {
            FarmId = farmId,
            Name = r.Name.Trim(),
            Location = r.Location,
            Description = r.Description,
            IsActive = true
        };
        db.Houses.Add(house);
        await db.SaveChangesAsync();
        return await GetHouseAsync(house.HouseId);
    }

    public async Task<HouseDto> UpdateHouseAsync(int id, NodeRequest r)
    {
        var house = await db.Houses.FindAsync(id) ?? throw ApiException.NotFound("House");
        (house.Name, house.Location, house.Description) = (r.Name.Trim(), r.Location, r.Description);
        await db.SaveChangesAsync();
        return await GetHouseAsync(id);
    }

    public async Task DeactivateHouseAsync(int id)
    {
        var house = await db.Houses.FindAsync(id) ?? throw ApiException.NotFound("House");
        house.IsActive = false;
        await db.SaveChangesAsync();
    }

    private async Task EnsureCodeFreeAsync(string code, int currentId)
    {
        if (await db.Farms.AnyAsync(f => f.FarmCode == code && f.FarmId != currentId))
            throw ApiException.Conflict("FarmCode already exists.");
    }

    private static void Apply(Farm farm, FarmRequest r)
    {
        farm.FarmCode = r.FarmCode.Trim();
        farm.Name = r.Name.Trim();
        farm.Address = r.Address;
        farm.Location = r.Location;
        farm.Description = r.Description;
    }
}