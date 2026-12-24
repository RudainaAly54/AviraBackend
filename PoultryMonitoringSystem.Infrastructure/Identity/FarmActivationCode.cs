namespace PoultryMonitoringSystem.Infrastructure.Identity;

public class FarmActivationCode
{
    public int CodeId { get; set; }
    public int FarmId { get; set; }
    public byte[] CodeHash { get; set; } = [];
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RedeemedAt { get; set; }
    public string? RedeemedByUserId { get; set; }
    public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}