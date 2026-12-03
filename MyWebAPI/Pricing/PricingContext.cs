using MyWebAPI.Models;

namespace MyWebAPI.Pricing;

// Вибір стратегії за промокодом або терміном оренди
public static class PricingResolver
{
    private const decimal SalePercent = 15m;
    private const decimal FixedAmount = 100m;
    private const int LongTermDays = 180;

    public static IPricingStrategy Resolve(string? promoCode, int durationDays) => promoCode switch
    {
        "SALE15" => new PercentageDiscountStrategy(SalePercent),
        "MINUS100" => new FixedDiscountStrategy(FixedAmount),
        _ => durationDays >= LongTermDays
                ? new LongTermDiscountStrategy()
                : new NoDiscountStrategy()
    };
}

// Context
public class PricingContext
{
    private IPricingStrategy _strategy = new NoDiscountStrategy();

    public string StrategyName => _strategy.GetType().Name;

    public void ApplyPromo(string? promoCode, int durationDays) =>
        _strategy = PricingResolver.Resolve(promoCode, durationDays);

    public decimal GetMonthlyRate(StorageBox box, int durationDays) =>
        _strategy.Apply(box, durationDays);
}