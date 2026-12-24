using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PoultryMonitoringSystem.Infrastructure.Identity;

namespace PoultryMonitoringSystem.Infrastructure.Services;

public record IssuedRefreshToken(string UserId, string Token, DateTime ExpiresAt);

public class RefreshTokenService(IdentityDbContext db)
{
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromDays(7);

    public Task<IssuedRefreshToken> IssueAsync(string userId) =>
        AddAsync(userId, Guid.NewGuid(), DateTime.UtcNow.Add(SessionLifetime));

    public async Task<IssuedRefreshToken?> RotateAsync(string rawToken)
    {
        var current = await FindAsync(rawToken);
        var now = DateTime.UtcNow;

        if (current is null || current.ExpiresAt <= now)
            return null;

        await using var tx = await db.Database.BeginTransactionAsync();

        var updated = await db.RefreshTokens
            .Where(t => t.Id == current.Id && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now));

        if (updated != 1)
        {
            await RevokeFamilyAsync(current.FamilyId);
            await tx.CommitAsync();
            return null;
        }

        var next = await AddAsync(current.UserId, current.FamilyId, current.ExpiresAt);
        await tx.CommitAsync();
        return next;
    }

    public async Task RevokeAsync(string rawToken)
    {
        var current = await FindAsync(rawToken);
        if (current is not null)
            await RevokeFamilyAsync(current.FamilyId);
    }

    public Task RevokeAllAsync(string userId)
    {
        var now = DateTime.UtcNow;
        return db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now));
    }

    private Task RevokeFamilyAsync(Guid familyId)
    {
        var now = DateTime.UtcNow;
        return db.RefreshTokens
            .Where(t => t.FamilyId == familyId && t.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now));
    }

    private Task<RefreshToken?> FindAsync(string rawToken)
    {
        var hash = Hash(rawToken);
        return db.RefreshTokens.AsNoTracking().SingleOrDefaultAsync(t => t.TokenHash == hash);
    }

    private async Task<IssuedRefreshToken> AddAsync(string userId, Guid familyId, DateTime expiresAt)
    {
        var raw = Convert.ToHexString(RandomNumberGenerator.GetBytes(64));

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = userId,
            TokenHash = Hash(raw),
            FamilyId = familyId,
            ExpiresAt = expiresAt
        });
        await db.SaveChangesAsync();

        return new IssuedRefreshToken(userId, raw, expiresAt);
    }

    private static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}