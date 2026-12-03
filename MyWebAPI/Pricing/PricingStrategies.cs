using MyWebAPI.Models;

namespace MyWebAPI.Pricing;

public interface IPricingStrategy
{
    decimal Apply(StorageBox box, int durationDays);
}

public class NoDiscountStrategy : IPricingStrategy
{
    public decimal Apply(StorageBox box, int durationDays) => box.MonthlyPrice;
}

// Знижка за довгий термін (стара логіка: 10% від 180 днів)
public class LongTermDiscountStrategy : IPricingStrategy
{
    private const decimal Percent = 10m;
    private const decimal FullPercent = 100m;

    public decimal Apply(StorageBox box, int durationDays) =>
        box.MonthlyPrice * (1 - Percent / FullPercent);
}

public class PercentageDiscountStrategy : IPricingStrategy
{
    private const decimal FullPercent = 100m;
    private readonly decimal _percent;
    public PercentageDiscountStrategy(decimal percent) => _percent = percent;

    public decimal Apply(StorageBox box, int durationDays) =>
        box.MonthlyPrice * (1 - _percent / FullPercent);
}

public class FixedDiscountStrategy : IPricingStrategy
{
    private const decimal MinPrice = 0m;
    private readonly decimal _amount;
    public FixedDiscountStrategy(decimal amount) => _amount = amount;

    public decimal Apply(StorageBox box, int durationDays) =>
        Math.Max(MinPrice, box.MonthlyPrice - _amount);
}