using WebBanDoNgotV3.Services.Patterns.Strategy;

namespace WebBanDoNgotV3.Services.Patterns.Factory
{
    public static class DiscountFactory
    {
        public static IDiscountStrategy Create(bool? loaiKm)
        {
            // loaiKm == true -> Giảm số tiền cố định (VNĐ)
            // loaiKm == false hoặc null -> Giảm theo %
            if (loaiKm == true)
            {
                return new FixedAmountDiscountStrategy();
            }
            return new PercentageDiscountStrategy();
        }
    }
}
