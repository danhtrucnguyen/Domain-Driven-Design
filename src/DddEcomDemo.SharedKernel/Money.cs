namespace DddEcomDemo.SharedKernel;

// [DDD] Value Object: Money
public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency = "VND") => new(0m, currency);

    public static Money operator +(Money a, Money b)
        => a.Currency == b.Currency
            ? new(a.Amount + b.Amount, a.Currency)
            : throw new InvalidOperationException("Currency mismatch");

    public static Money operator *(Money a, int qty) => new(a.Amount * qty, a.Currency);

    public override string ToString() => $"{Amount:n0} {Currency}";
}
