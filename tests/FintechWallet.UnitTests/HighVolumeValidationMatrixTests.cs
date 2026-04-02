using FintechWallet.Application.DTOs;
using FintechWallet.Application.Validation;
using FluentAssertions;

namespace FintechWallet.UnitTests;

public class HighVolumeValidationMatrixTests
{
    public static IEnumerable<object[]> DepositCases()
    {
        for (var i = -5; i <= 54; i++)
        {
            var amount = i * 250m;
            var isValid = amount > 0 && amount <= 100_000m;
            yield return [amount, isValid];
        }
    }

    public static IEnumerable<object[]> TransferCases()
    {
        for (var i = 0; i < 60; i++)
        {
            var amount = i switch
            {
                0 => 0m,
                1 => -10m,
                _ => i * 175m
            };

            var sourceId = Guid.NewGuid();
            var destinationId = i % 7 == 0 ? sourceId : Guid.NewGuid();
            var isValid = amount > 0 && amount <= 100_000m && destinationId != sourceId;
            yield return [sourceId, destinationId, amount, isValid];
        }
    }

    [Theory]
    [MemberData(nameof(DepositCases))]
    public void DepositValidator_HighVolumeMatrix(decimal amount, bool isValid)
    {
        var validator = new DepositRequestValidator();
        var result = validator.Validate(new DepositRequest(Guid.NewGuid(), amount, "batch", "idem-batch"));
        result.IsValid.Should().Be(isValid);
    }

    [Theory]
    [MemberData(nameof(TransferCases))]
    public void TransferValidator_HighVolumeMatrix(Guid sourceWalletId, Guid destinationWalletId, decimal amount, bool isValid)
    {
        var validator = new TransferRequestValidator();
        var result = validator.Validate(new TransferRequest(sourceWalletId, destinationWalletId, amount, "batch transfer", "idem-batch"));
        result.IsValid.Should().Be(isValid);
    }
}
