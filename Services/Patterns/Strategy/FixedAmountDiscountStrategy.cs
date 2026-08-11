namespace WebBanDoNgotV3.Services.Patterns.Strategy
{
    public class FixedAmountDiscountStrategy : IDiscountStrategy
    {
        public decimal CalculateDiscount(decimal currentTotal, decimal promoValue)
        {
            var result = currentTotal - promoValue;
            return result < 0 ? 0 : result;
        }
    }
}
