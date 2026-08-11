using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Strategy
{
    public class BankingPaymentStrategy : IPaymentStrategy
    {
        public string GetPaymentMethodName() => "Chuyển khoản Ngân hàng (QR / Webhook)";

        public bool RequiresOnlineWebhook() => true;

        public void ProcessPaymentOrder(HoaDon order)
        {
            order.PhuongThucTt = "BANKING";
            order.DaThanhToan = false;
            order.TinhTrang = "Chờ xác nhận (Chờ chuyển khoản)";
        }
    }
}
