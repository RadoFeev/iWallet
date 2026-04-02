using FintechWallet.Domain.Common;
using FintechWallet.Domain.Enums;

namespace FintechWallet.Domain.Entities;

public class UserAccount : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string TimeZone { get; set; } = "UTC";
    public decimal DailyTransferLimit { get; set; } = 5_000m;
    public decimal DailyWithdrawalLimit { get; set; } = 2_500m;
    public ICollection<UserRole> Roles { get; set; } = new List<UserRole>();
    public ICollection<UserSession> Sessions { get; set; } = new List<UserSession>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    public string FullName => $"{FirstName} {LastName}".Trim();

    public bool HasRole(RoleType role) => Roles.Any(r => r.Role == role);
}

public class UserRole : BaseEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }
    public RoleType Role { get; set; }
}

public class UserSession : BaseEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }
    public string DeviceName { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public DateTime LastSeenUtc { get; set; } = DateTime.UtcNow;
    public bool IsRevoked { get; set; }
}

public class RefreshToken : BaseEntity
{
    public Guid UserAccountId { get; set; }
    public UserAccount? UserAccount { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresUtc { get; set; }
    public bool IsRevoked { get; set; }
    public string DeviceName { get; set; } = string.Empty;
}
