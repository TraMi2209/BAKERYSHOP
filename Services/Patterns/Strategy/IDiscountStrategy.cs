namespace WebBanDoNgotV3.Services.Patterns.Strategy
{
    public interface IDiscountStrategy
    {
        decimal CalculateDiscount(decimal currentTotal, decimal promoValue);
    }
}
