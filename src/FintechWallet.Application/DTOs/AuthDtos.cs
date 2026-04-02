using FintechWallet.Domain.Enums;

namespace FintechWallet.Application.DTOs;

public record RegisterRequest(string Email, string Password, string FirstName, string LastName, string PhoneNumber);
public record LoginRequest(string Email, string Password, string DeviceName);
public record RefreshTokenRequest(string RefreshToken, string DeviceName);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string ResetCode, string NewPassword);
public record ChangePasswordRequest(string CurrentPassword, string NewPassword);
public record UpdateProfileRequest(string FirstName, string LastName, string PhoneNumber, string TimeZone);
public record AssignRoleRequest(Guid UserId, RoleType Role);
public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresUtc, UserSummaryDto User);
public record SessionDto(Guid Id, string DeviceName, string IpAddress, DateTime LastSeenUtc, bool IsRevoked);
public record UserSummaryDto(Guid Id, string Email, string FullName, string PhoneNumber, IReadOnlyCollection<RoleType> Roles, bool IsActive);
