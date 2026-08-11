using WebBanDoNgotV3.Services.Patterns.Singleton;

namespace WebBanDoNgotV3.Services.Patterns.Observer
{
    /// <summary>
    /// Observer Pattern — Concrete Observer:
    /// Khi đơn hàng thay đổi trạng thái, observer này ghi log thông qua Singleton Logger.
    /// (Kết hợp Observer + Singleton Pattern)
    /// </summary>
    public class LoggingObserver : IOrderObserver
    {
        public void Update(int orderId, string newStatus, int? userId)
        {
            OrderLoggerService.Instance.Log(
                $"[Observer] Đơn hàng #{orderId} (User #{userId}) → Trạng thái mới: {newStatus}");
        }
    }
}
