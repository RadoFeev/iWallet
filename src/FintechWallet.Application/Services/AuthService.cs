using FintechWallet.Application.Abstractions;
using FintechWallet.Application.DTOs;
using FintechWallet.Application.Models;
using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FintechWallet.Application.Services;

public class AuthService(
    IAppDbContext dbContext,
    IPasswordService passwordService,
    ITokenService tokenService,
    ILogger<AuthService> logger)
{
    public async Task<ApiResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await dbContext.Users.AnyAsync(x => x.Email == email, cancellationToken))
        {
            return ApiResult<AuthResponse>.Fail("auth.email_exists", "A user with this email already exists.");
        }

        var user = new UserAccount
        {
            Email = email,
            PasswordHash = passwordService.HashPassword(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            Roles = [new UserRole { Role = RoleType.Customer }]
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Registered new user {Email}", user.Email);
        return ApiResult<AuthResponse>.Ok(tokenService.CreateTokens(user), "Registration successful.");
    }

    public async Task<ApiResult<AuthResponse>> LoginAsync(LoginRequest request, string ipAddress, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await dbContext.Users
            .Include(x => x.Roles)
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);

        if (user is null || !passwordService.VerifyPassword(user.PasswordHash, request.Password))
        {
            return ApiResult<AuthResponse>.Fail("auth.invalid_credentials", "Invalid credentials.");
        }

        var auth = tokenService.CreateTokens(user);
        dbContext.UserSessions.Add(new UserSession
        {
            UserAccountId = user.Id,
            DeviceName = request.DeviceName,
            IpAddress = ipAddress,
            LastSeenUtc = DateTime.UtcNow
        });
        dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserAccountId = user.Id,
            Token = auth.RefreshToken,
            DeviceName = request.DeviceName,
            ExpiresUtc = auth.ExpiresUtc.AddDays(14)
        });
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<AuthResponse>.Ok(auth);
    }

    public async Task<ApiResult<AuthResponse>> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var refreshToken = await dbContext.RefreshTokens
            .Include(x => x.UserAccount!)
            .ThenInclude(x => x.Roles)
            .FirstOrDefaultAsync(x => x.Token == request.RefreshToken && !x.IsRevoked, cancellationToken);

        if (refreshToken is null || refreshToken.ExpiresUtc < DateTime.UtcNow)
        {
            return ApiResult<AuthResponse>.Fail("auth.refresh_invalid", "Refresh token is invalid or expired.");
        }

        refreshToken.IsRevoked = true;
        refreshToken.Touch();

        var auth = tokenService.CreateTokens(refreshToken.UserAccount!);
        dbContext.RefreshTokens.Add(new RefreshToken
        {
            UserAccountId = refreshToken.UserAccountId,
            Token = auth.RefreshToken,
            ExpiresUtc = auth.ExpiresUtc.AddDays(14),
            DeviceName = request.DeviceName
        });

        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<AuthResponse>.Ok(auth);
    }

    public async Task<ApiResult<bool>> LogoutAsync(Guid userId, string refreshToken, CancellationToken cancellationToken)
    {
        var token = await dbContext.RefreshTokens.FirstOrDefaultAsync(x => x.UserAccountId == userId && x.Token == refreshToken, cancellationToken);
        if (token is null)
        {
            return ApiResult<bool>.Fail("auth.refresh_missing", "Refresh token was not found.");
        }

        token.IsRevoked = true;
        token.Touch();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Session revoked.");
    }

    public async Task<List<SessionDto>> GetSessionsAsync(Guid userId, CancellationToken cancellationToken) =>
        await dbContext.UserSessions
            .Where(x => x.UserAccountId == userId)
            .OrderByDescending(x => x.LastSeenUtc)
            .Select(x => new SessionDto(x.Id, x.DeviceName, x.IpAddress, x.LastSeenUtc, x.IsRevoked))
            .ToListAsync(cancellationToken);

    public async Task<ApiResult<UserSummaryDto>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.Include(x => x.Roles).FirstAsync(x => x.Id == userId, cancellationToken);
        user.FirstName = request.FirstName;
        user.LastName = request.LastName;
        user.PhoneNumber = request.PhoneNumber;
        user.TimeZone = request.TimeZone;
        user.Touch();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<UserSummaryDto>.Ok(ToUserSummary(user));
    }

    public async Task<ApiResult<bool>> ChangePasswordAsync(Guid userId, ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.FirstAsync(x => x.Id == userId, cancellationToken);
        if (!passwordService.VerifyPassword(user.PasswordHash, request.CurrentPassword))
        {
            return ApiResult<bool>.Fail("auth.password_invalid", "Current password is incorrect.");
        }

        user.PasswordHash = passwordService.HashPassword(request.NewPassword);
        user.Touch();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Password updated.");
    }

    public async Task<ApiResult<bool>> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken)
    {
        var exists = await dbContext.Users.AnyAsync(x => x.Email == request.Email.Trim().ToLowerInvariant(), cancellationToken);
        return ApiResult<bool>.Ok(exists, "If the account exists, a reset instruction has been simulated.");
    }

    public async Task<ApiResult<bool>> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Email == request.Email.Trim().ToLowerInvariant(), cancellationToken);
        if (user is null || request.ResetCode != "DEMO-RESET-CODE")
        {
            return ApiResult<bool>.Fail("auth.reset_invalid", "Reset code is invalid.");
        }

        user.PasswordHash = passwordService.HashPassword(request.NewPassword);
        user.Touch();
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResult<bool>.Ok(true, "Password reset complete.");
    }

    public async Task<ApiResult<bool>> AssignRoleAsync(AssignRoleRequest request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users.Include(x => x.Roles).FirstAsync(x => x.Id == request.UserId, cancellationToken);
        if (!user.HasRole(request.Role))
        {
            user.Roles.Add(new UserRole { Role = request.Role, UserAccountId = user.Id });
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return ApiResult<bool>.Ok(true, "Role assignment processed.");
    }

    public static UserSummaryDto ToUserSummary(UserAccount user) =>
        new(user.Id, user.Email, user.FullName, user.PhoneNumber, user.Roles.Select(x => x.Role).ToArray(), user.IsActive);
}
