using FintechWallet.Application.Abstractions;
using FintechWallet.Application.DTOs;
using FintechWallet.Application.Services;
using FintechWallet.Domain.Entities;
using FintechWallet.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace FintechWallet.UnitTests;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_CreatesCustomerRole()
    {
        await using var db = TestDbFactory.CreateContext();
        var service = CreateService(db);

        var result = await service.RegisterAsync(new RegisterRequest("new@user.com", "Password1!", "New", "User", "123"), CancellationToken.None);

        result.Success.Should().BeTrue();
        db.Users.Single().Roles.Should().ContainSingle(x => x.Role == RoleType.Customer);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_Fails()
    {
        await using var db = TestDbFactory.CreateContext();
        db.Users.Add(new UserAccount { Email = "existing@user.com", PasswordHash = "hashed" });
        await db.SaveChangesAsync();
        var service = CreateService(db);

        var result = await service.RegisterAsync(new RegisterRequest("existing@user.com", "Password1!", "Existing", "User", "123"), CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Code.Should().Be("auth.email_exists");
    }

    [Theory]
    [InlineData("Password1!", "Password1!", true)]
    [InlineData("Password1!", "Wrong1!", false)]
    [InlineData("Admin123!", "Admin123!", true)]
    [InlineData("Admin123!", "Admin123", false)]
    [InlineData("Complex!2026", "Complex!2026", true)]
    [InlineData("Complex!2026", "complex!2026", false)]
    [InlineData("Customer123!", "Customer123!", true)]
    [InlineData("Customer123!", "Customer123", false)]
    [InlineData("EdgeCase#", "EdgeCase#", true)]
    [InlineData("EdgeCase#", "Another", false)]
    public async Task LoginAsync_CoversCredentialMatrix(string storedPassword, string providedPassword, bool shouldSucceed)
    {
        await using var db = TestDbFactory.CreateContext();
        var service = CreateService(db);
        var hash = new FakePasswordService().HashPassword(storedPassword);

        db.Users.Add(new UserAccount
        {
            Email = "login@test.com",
            PasswordHash = hash,
            Roles = [new UserRole { Role = RoleType.Customer }]
        });
        await db.SaveChangesAsync();

        var result = await service.LoginAsync(new LoginRequest("login@test.com", providedPassword, "Chrome"), "127.0.0.1", CancellationToken.None);

        result.Success.Should().Be(shouldSucceed);
    }

    [Fact]
    public async Task ForgotPasswordAsync_ReturnsSuccess()
    {
        await using var db = TestDbFactory.CreateContext();
        var service = CreateService(db);
        var result = await service.ForgotPasswordAsync(new ForgotPasswordRequest("noone@test.com"), CancellationToken.None);
        result.Success.Should().BeTrue();
    }

    [Theory]
    [InlineData("DEMO-RESET-CODE", true)]
    [InlineData("WRONG", false)]
    [InlineData("", false)]
    [InlineData("demo-reset-code", false)]
    public async Task ResetPasswordAsync_CoversResetCodeMatrix(string resetCode, bool shouldSucceed)
    {
        await using var db = TestDbFactory.CreateContext();
        db.Users.Add(new UserAccount { Email = "reset@test.com", PasswordHash = "hash" });
        await db.SaveChangesAsync();
        var service = CreateService(db);

        var result = await service.ResetPasswordAsync(new ResetPasswordRequest("reset@test.com", resetCode, "NewPassword1!"), CancellationToken.None);
        result.Success.Should().Be(shouldSucceed);
    }

    [Theory]
    [InlineData("OldPass1!", "NewPass1!", true)]
    [InlineData("OldPass1!", "OldPass1!", true)]
    [InlineData("Wrong", "NewPass1!", false)]
    [InlineData("oldpass1!", "NewPass1!", false)]
    public async Task ChangePasswordAsync_CoversCurrentPasswordMatrix(string currentPassword, string newPassword, bool shouldSucceed)
    {
        await using var db = TestDbFactory.CreateContext();
        var hasher = new FakePasswordService();
        var user = new UserAccount { Email = "change@test.com", PasswordHash = hasher.HashPassword("OldPass1!") };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        var service = CreateService(db, hasher);

        var result = await service.ChangePasswordAsync(user.Id, new ChangePasswordRequest(currentPassword, newPassword), CancellationToken.None);
        result.Success.Should().Be(shouldSucceed);
    }

    private static AuthService CreateService(FintechWallet.Infrastructure.Data.AppDbContext db, IPasswordService? passwordService = null)
        => new(db, passwordService ?? new FakePasswordService(), new FakeTokenService(), NullLogger<AuthService>.Instance);

    private sealed class FakePasswordService : IPasswordService
    {
        public string HashPassword(string password) => $"hashed::{password}";
        public bool VerifyPassword(string hashedPassword, string providedPassword) => hashedPassword == HashPassword(providedPassword);
    }

    private sealed class FakeTokenService : ITokenService
    {
        public AuthResponse CreateTokens(UserAccount user) =>
            new("access-token", "refresh-token", DateTime.UtcNow.AddMinutes(30), AuthService.ToUserSummary(user));
    }
}
