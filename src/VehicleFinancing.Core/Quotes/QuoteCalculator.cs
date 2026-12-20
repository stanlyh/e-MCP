namespace VehicleFinancing.Core.Quotes;

public sealed record QuoteResult(decimal Principal, decimal MonthlyPayment, decimal TotalInterest);

public sealed class QuoteCalculator
{
    public const int MinMonths = 6;
    public const int MaxMonths = 84;

    public QuoteResult Calculate(decimal price, decimal downPayment, decimal annualRate, int months)
    {
        if (price <= 0)
            throw new DomainException("price must be greater than 0.");
        if (downPayment < 0 || downPayment >= price)
            throw new DomainException("downPayment must be at least 0 and lower than the vehicle price.");
        if (annualRate is < 0 or > 100)
            throw new DomainException("annualRate must be between 0 and 100.");
        if (months is < MinMonths or > MaxMonths)
            throw new DomainException($"months must be between {MinMonths} and {MaxMonths}.");

        var principal = price - downPayment;
        if (annualRate == 0)
            return new(principal, RoundMoney(principal / months), 0);

        // Fixed installment: P * r / (1 - (1 + r)^-n)
        var monthlyRate = (double)annualRate / 100 / 12;
        var factor = monthlyRate / (1 - Math.Pow(1 + monthlyRate, -months));
        var payment = RoundMoney(principal * (decimal)factor);

        return new(principal, payment, payment * months - principal);
    }

    private static decimal RoundMoney(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
