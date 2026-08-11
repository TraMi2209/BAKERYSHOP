namespace WebBanDoNgotV3.Services.Patterns.Strategy
{
    public class PercentageDiscountStrategy : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal currentTotal, decimal promoValue)
        {
            var discount = currentTotal * promoValue / 100m;
            var result = currentTotal - discount;
            return result < 0 ? 0 : result;
        }
    }
}
