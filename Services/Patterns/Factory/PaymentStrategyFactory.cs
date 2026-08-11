using WebBanDoNgotV3.Services.Patterns.Strategy;

namespace WebBanDoNgotV3.Services.Patterns.Factory
{
    public static class PaymentStrategyFactory
    {
        public static IPaymentStrategy Create(string? method)
        {
            if (!string.IsNullOrEmpty(method))
            {
                var normalized = method.Trim().ToUpper();
                if (normalized == "BANKING" || normalized == "CHUYEN_KHOAN" || normalized == "WEBHOOK" || normalized == "SEPAY")
                {
                    return new BankingPaymentStrategy();
                }
            }
            return new CodPaymentStrategy();
        }
    }
}
