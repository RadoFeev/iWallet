using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FintechWallet.Application.Abstractions;
using FintechWallet.Application.DTOs;
using FintechWallet.Application.Options;
using FintechWallet.Application.Services;
using FintechWallet.Domain.Entities;
using FintechWallet.Infrastructure.Data;
using FintechWallet.Infrastructure.Jobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Quartz;

namespace FintechWallet.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres") ??
                               "Host=localhost;Port=5432;Database=fintech_wallet;Username=postgres;Password=postgres";

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<AuthService>();
        services.AddScoped<WalletService>();
        services.AddScoped<TransactionService>();
        services.AddScoped<NotificationService>();
        services.AddScoped<SupportTicketService>();
        services.AddScoped<AdminService>();
        services.AddScoped<ReportingService>();

        services.AddQuartz(config =>
        {
            var summaryKey = new JobKey(nameof(DailySummaryJob));
            config.AddJob<DailySummaryJob>(opts => opts.WithIdentity(summaryKey));
            config.AddTrigger(opts => opts.ForJob(summaryKey).WithIdentity("daily-summary-trigger").WithCronSchedule("0 0 1 * * ?"));

            var cleanupKey = new JobKey(nameof(ArchiveJob));
            config.AddJob<ArchiveJob>(opts => opts.WithIdentity(cleanupKey));
            config.AddTrigger(opts => opts.ForJob(cleanupKey).WithIdentity("archive-trigger").WithCronSchedule("0 0 2 * * ?"));
        });

        services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);
        return services;
    }
}

internal sealed class PasswordService : IPasswordService
{
    public string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 10_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var parts = hashedPassword.Split('.');
        if (parts.Length != 2)
        {
            return false;
        }

        var salt = Convert.FromBase64String(parts[0]);
        var expected = Convert.FromBase64String(parts[1]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(providedPassword, salt, 10_000, HashAlgorithmName.SHA256, 32);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}

internal sealed class TokenService(IOptions<JwtOptions> options) : ITokenService
{
    public AuthResponse CreateTokens(UserAccount user)
    {
        var jwt = options.Value;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(jwt.AccessTokenMinutes);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Name, user.FullName),
            new("user_id", user.Id.ToString())
        };

        claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role.Role.ToString())));

        var token = new JwtSecurityToken(
            issuer: jwt.Issuer,
            audience: jwt.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return new AuthResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            Convert.ToHexString(RandomNumberGenerator.GetBytes(48)),
            expires,
            AuthService.ToUserSummary(user));
    }
}
