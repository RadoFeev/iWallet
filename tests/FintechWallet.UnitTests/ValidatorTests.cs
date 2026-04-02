using FintechWallet.Application.DTOs;
using FintechWallet.Application.Validation;
using FintechWallet.Domain.Enums;
using FluentAssertions;

namespace FintechWallet.UnitTests;

public class ValidatorTests
{
    [Theory]
    [InlineData("", false)]
    [InlineData("a", false)]
    [InlineData("abc", true)]
    [InlineData("USD", true)]
    [InlineData("EURO", false)]
    [InlineData("12", false)]
    [InlineData("GBP", true)]
    [InlineData("usd", true)]
    [InlineData("JPY", true)]
    [InlineData("CAD", true)]
    public void CreateWalletValidator_CoversCurrencyMatrix(string currency, bool isValid)
    {
        var validator = new CreateWalletRequestValidator();
        var result = validator.Validate(new CreateWalletRequest("Demo", currency));
        result.IsValid.Should().Be(isValid);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("bad", false)]
    [InlineData("a@b", true)]
    [InlineData("customer@example.com", true)]
    [InlineData("ops@company.io", true)]
    [InlineData("name.surname@corp.com", true)]
    [InlineData("user@", false)]
    [InlineData("@mail.com", false)]
    [InlineData("test@test", true)]
    [InlineData("valid+alias@example.org", true)]
    public void RegisterValidator_CoversEmailMatrix(string email, bool isValid)
    {
        var validator = new RegisterRequestValidator();
        var model = new RegisterRequest(email, "Password1!", "Olivia", "Carter", "123");
        var result = validator.Validate(model);
        result.IsValid.Should().Be(isValid);
    }

    [Theory]
    [InlineData("short", false)]
    [InlineData("1234567", false)]
    [InlineData("12345678", true)]
    [InlineData("Password1!", true)]
    [InlineData("Complex!2026", true)]
    [InlineData("", false)]
    [InlineData("        ", true)]
    [InlineData("EdgeCase#", true)]
    [InlineData("Abcdefgh", true)]
    [InlineData("A1!", false)]
    public void RegisterValidator_CoversPasswordMatrix(string password, bool isValid)
    {
        var validator = new RegisterRequestValidator();
        var model = new RegisterRequest("customer@example.com", password, "Olivia", "Carter", "123");
        var result = validator.Validate(model);
        result.IsValid.Should().Be(isValid);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    [InlineData(0.01, true)]
    [InlineData(1, true)]
    [InlineData(100, true)]
    [InlineData(1000, true)]
    [InlineData(10000, true)]
    [InlineData(100000, true)]
    [InlineData(100000.01, false)]
    [InlineData(99999.99, true)]
    public void DepositValidator_CoversAmountMatrix(decimal amount, bool isValid)
    {
        var validator = new DepositRequestValidator();
        var model = new DepositRequest(Guid.NewGuid(), amount, "funding", "idem-1");
        var result = validator.Validate(model);
        result.IsValid.Should().Be(isValid);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(-10, false)]
    [InlineData(1, true)]
    [InlineData(50, true)]
    [InlineData(500, true)]
    [InlineData(5000, true)]
    [InlineData(50000, true)]
    [InlineData(100000, true)]
    [InlineData(100001, false)]
    [InlineData(250000, false)]
    public void WithdrawalValidator_CoversAmountMatrix(decimal amount, bool isValid)
    {
        var validator = new WithdrawRequestValidator();
        var model = new WithdrawRequest(Guid.NewGuid(), amount, "withdraw");
        var result = validator.Validate(model);
        result.IsValid.Should().Be(isValid);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("x", true)]
    [InlineData("idem-001", true)]
    [InlineData("123456789012345678901234567890", true)]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa", false)]
    [InlineData("wallet-transfer-01", true)]
    [InlineData("deposit-2026-04-01", true)]
    [InlineData("!@#$%", true)]
    [InlineData(" ", false)]
    [InlineData("abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyz", true)]
    public void DepositValidator_CoversIdempotencyMatrix(string key, bool isValid)
    {
        var validator = new DepositRequestValidator();
        var model = new DepositRequest(Guid.NewGuid(), 10m, "funding", key);
        var result = validator.Validate(model);
        result.IsValid.Should().Be(isValid);
    }

    [Theory]
    [InlineData(true, 10)]
    [InlineData(false, 10)]
    [InlineData(true, 500)]
    [InlineData(false, 500)]
    [InlineData(true, 2000)]
    [InlineData(false, 2000)]
    [InlineData(true, 7500)]
    [InlineData(false, 7500)]
    [InlineData(true, 100000)]
    [InlineData(false, 100000)]
    public void TransferValidator_CoversSameWalletRule(bool sameWallet, decimal amount)
    {
        var sourceId = Guid.NewGuid();
        var destinationId = sameWallet ? sourceId : Guid.NewGuid();
        var validator = new TransferRequestValidator();
        var model = new TransferRequest(sourceId, destinationId, amount, "transfer", "idem");
        var result = validator.Validate(model);
        result.IsValid.Should().Be(!sameWallet);
    }

    [Theory]
    [InlineData("", "", false)]
    [InlineData("Subject", "", false)]
    [InlineData("", "Long enough message", false)]
    [InlineData("Password reset", "Too short", false)]
    [InlineData("Password reset", "Long enough support message", true)]
    [InlineData("Transfer dispute", "I need help with a pending transfer.", true)]
    [InlineData("Wallet locked", "Please check why my wallet was frozen.", true)]
    [InlineData("x", "123456789", false)]
    [InlineData("x", "1234567890", true)]
    [InlineData("Operations", "Need confirmation on transfer reversal workflow.", true)]
    public void SupportTicketValidator_CoversMatrix(string subject, string description, bool isValid)
    {
        var validator = new CreateSupportTicketRequestValidator();
        var model = new CreateSupportTicketRequest(subject, description, SupportTicketPriority.Medium);
        var result = validator.Validate(model);
        result.IsValid.Should().Be(isValid);
    }
}
