using BurgerOrderingSystem.Domain.Common;

namespace BurgerOrderingSystem.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RevokedAtUtc { get; set; }

    public Guid AppUserId { get; set; }
    public AppUser AppUser { get; set; } = null!;

    public bool IsActive => !IsRevoked && DateTime.UtcNow <= ExpiresAtUtc;
}
