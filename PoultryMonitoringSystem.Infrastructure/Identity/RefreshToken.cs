using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PoultryMonitoringSystem.Infrastructure.Identity;

[Index(nameof(TokenHash), IsUnique = true)]
[Index(nameof(FamilyId))]
public class RefreshToken
{
    public int Id { get; set; }

    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [MaxLength(64)]
    public string TokenHash { get; set; } = string.Empty;

    public Guid FamilyId { get; set; }

    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}