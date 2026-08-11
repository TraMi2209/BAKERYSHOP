using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Observer
{
    /// <summary>
    /// Observer Pattern — Concrete Observer:
    /// Khi đơn hàng thay đổi trạng thái, observer này tạo thông báo (ThongBao) trong Database
    /// để người dùng nhận được notification trên giao diện.
    /// </summary>
    public class NotificationObserver : IOrderObserver
    {
        private readonly BakeryShopContext _context;

        public NotificationObserver(BakeryShopContext context)
        {
            _context = context;
        }

        public void Update(int orderId, string newStatus, int? userId)
        {
            if (userId == null) return;

            var notification = new ThongBao
            {
                IdUser = userId.Value,
                TieuDe = "Cập nhật đơn hàng",
                NoiDung = $"Đơn hàng #{orderId} của bạn đã được cập nhật trạng thái: {newStatus}.",
                Link = "/Account/OrderHistory",
                DaDoc = false,
                NgayTao = DateTime.Now
            };

            _context.ThongBaos.Add(notification);
            // Lưu ý: SaveChangesAsync() sẽ được gọi ở Controller sau khi tất cả observer xử lý xong
        }
    }
}
