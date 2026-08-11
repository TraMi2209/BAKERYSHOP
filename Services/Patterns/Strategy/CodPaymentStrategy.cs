using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Strategy
{
    public class CodPaymentStrategy : IPaymentStrategy
    {
        public string GetPaymentMethodName() => "COD (Thanh toán khi nhận hàng)";

        public bool RequiresOnlineWebhook() => false;

        public void ProcessPaymentOrder(HoaDon order)
        {
            order.PhuongThucTt = "COD";
            order.DaThanhToan = false;
            order.TinhTrang = "Chờ xác nhận";
        }
    }
}
