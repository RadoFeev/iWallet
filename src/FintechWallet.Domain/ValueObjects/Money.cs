namespace FintechWallet.Domain.ValueObjects;

public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency) => new(0m, currency.ToUpperInvariant());

    public Money Add(decimal delta) => new(Amount + delta, Currency);

    public Money Subtract(decimal delta) => new(Amount - delta, Currency);

    public void EnsureSameCurrency(Money other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Currency mismatch.");
        }
    }
}
