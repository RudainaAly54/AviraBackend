using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Core.Constants;
using PoultryMonitoringSystem.Core.DTOs.Management;
using PoultryMonitoringSystem.Infrastructure.Identity;
using PoultryMonitoringSystem.Infrastructure.Models;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public class FarmerService(
    UserManager<ApplicationUser> users,
    IdentityDbContext identityDb,
    PoultryMonitoringDBContext db,
    RefreshTokenService refreshTokens)
{
    public async Task<FarmerDto> CreateAsync(CreateFarmerRequest request)
    {
        await EnsureFarmsAsync(request.FarmIds);
        var email = request.Email.Trim();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = request.FullName.Trim(),
            IsActive = true
        };

        await using var tx = await identityDb.Database.BeginTransactionAsync();
        Check(await users.CreateAsync(user, request.Password));
        Check(await users.AddToRoleAsync(user, RoleNames.FarmAdmin));
        foreach (var farmId in request.FarmIds.Distinct())
            await LinkAsync(user.Id, farmId);
        await tx.CommitAsync();

        return await GetAsync(user.Id);
    }

    public async Task<List<FarmerDto>> GetAllAsync()
    {
        var farmers = await users.GetUsersInRoleAsync(RoleNames.FarmAdmin);
        var ids = farmers.Select(u => u.Id).ToList();
        var links = await db.FarmUsers.AsNoTracking()
            .Where(f => f.IsActive && ids.Contains(f.UserId))
            .Select(f => new { f.UserId, f.FarmId })
            .ToListAsync();

        return farmers.Select(u => new FarmerDto(u.Id, u.FullName, u.Email!, u.IsActive,
            links.Where(l => l.UserId == u.Id).Select(l => l.FarmId).ToArray())).ToList();
    }

    public async Task<FarmerDto> GetAsync(string id)
    {
        var u = await FindFarmerAsync(id);
        var farmIds = await db.FarmUsers.Where(f => f.UserId == id && f.IsActive)
            .Select(f => f.FarmId).ToArrayAsync();
        return new FarmerDto(u.Id, u.FullName, u.Email!, u.IsActive, farmIds);
    }

    public async Task<FarmerDto> UpdateAsync(string id, UpdateFarmerRequest request)
    {
        var user = await FindFarmerAsync(id);
        await EnsureFarmsAsync(request.FarmIds);

        await using var tx = await identityDb.Database.BeginTransactionAsync();
        user.FullName = request.FullName.Trim();
        user.Email = user.UserName = request.Email.Trim();
        Check(await users.UpdateAsync(user));

        await identityDb.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE dbo.FarmUsers SET IsActive = 0 WHERE UserId = {id}");
        foreach (var farmId in request.FarmIds.Distinct())
            await LinkAsync(id, farmId);
        await tx.CommitAsync();

        return await GetAsync(id);
    }

    public async Task SetStatusAsync(string id, bool isActive)
    {
        var user = await FindFarmerAsync(id);
        user.IsActive = isActive;
        Check(await users.UpdateAsync(user));
        if (!isActive)
            await refreshTokens.RevokeAllAsync(id);
    }

    public Task LinkAsync(string userId, int farmId) =>
        identityDb.Database.ExecuteSqlInterpolatedAsync($"""
            UPDATE dbo.FarmUsers SET IsActive = 1, FarmRole = {RoleNames.FarmAdmin}
            WHERE FarmId = {farmId} AND UserId = {userId};
            IF @@ROWCOUNT = 0
                INSERT INTO dbo.FarmUsers (FarmId, UserId, FarmRole, IsActive)
                VALUES ({farmId}, {userId}, {RoleNames.FarmAdmin}, 1);
            """);

    private async Task<ApplicationUser> FindFarmerAsync(string id)
    {
        var user = await users.FindByIdAsync(id);
        return user is not null && await users.IsInRoleAsync(user, RoleNames.FarmAdmin)
            ? user
            : throw ApiException.NotFound("Farmer");
    }

    private async Task EnsureFarmsAsync(int[] farmIds)
    {
        var ids = farmIds.Distinct().ToList();
        if (await db.Farms.CountAsync(f => ids.Contains(f.FarmId) && f.IsActive) != ids.Count)
            throw ApiException.BadRequest("One or more farms do not exist or are inactive.");
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw ApiException.BadRequest(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}