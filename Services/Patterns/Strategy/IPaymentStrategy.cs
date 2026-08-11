using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Strategy
{
    public interface IPaymentStrategy
    {
        string GetPaymentMethodName();
        bool RequiresOnlineWebhook();
        void ProcessPaymentOrder(HoaDon order);
    }
}
