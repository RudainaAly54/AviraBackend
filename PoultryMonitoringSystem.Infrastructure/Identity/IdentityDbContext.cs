using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PoultryMonitoringSystem.Infrastructure.Identity;

public class IdentityDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<FarmActivationCode> FarmActivationCodes => Set<FarmActivationCode>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<FarmActivationCode>(entity =>
        {
            // The table already exists (created by SQL script), so EF must never manage it
            entity.ToTable("FarmActivationCodes", t => t.ExcludeFromMigrations());

            entity.HasKey(e => e.CodeId);
            entity.Property(e => e.CodeHash).HasMaxLength(32).IsRequired();
            entity.Property(e => e.ExpiresAt).HasPrecision(3);
            entity.Property(e => e.RedeemedAt).HasPrecision(3);
            entity.Property(e => e.CreatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.RedeemedByUserId).HasMaxLength(450);
            entity.Property(e => e.CreatedByUserId).HasMaxLength(450).IsRequired();
            entity.HasIndex(e => e.CodeHash).IsUnique();
        });
    }
}