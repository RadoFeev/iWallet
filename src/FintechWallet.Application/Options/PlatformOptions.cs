namespace FintechWallet.Application.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "FintechWalletPlatform";
    public string Audience { get; set; } = "FintechWalletPlatform.Client";
    public string SecretKey { get; set; } = "super-secret-development-key-change-me";
    public int AccessTokenMinutes { get; set; } = 30;
    public int RefreshTokenDays { get; set; } = 14;
}

public class FraudOptions
{
    public const string SectionName = "Fraud";
    public decimal ReviewThresholdAmount { get; set; } = 2_000m;
    public decimal HighRiskAmount { get; set; } = 7_500m;
    public int MaxTransfersPerHour { get; set; } = 5;
}
