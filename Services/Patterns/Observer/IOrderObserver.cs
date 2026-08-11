namespace WebBanDoNgotV3.Services.Patterns.Observer
{
    /// <summary>
    /// Observer Pattern — Interface Observer:
    /// Định nghĩa phương thức Update() mà tất cả observer phải implement.
    /// Khi Subject (đơn hàng) thay đổi trạng thái, nó sẽ gọi Update() trên tất cả observer đã đăng ký.
    /// </summary>
    public interface IOrderObserver
    {
        /// <summary>
        /// Được gọi khi đơn hàng thay đổi trạng thái.
        /// </summary>
        /// <param name="orderId">Mã đơn hàng</param>
        /// <param name="newStatus">Trạng thái mới</param>
        /// <param name="userId">Mã người dùng sở hữu đơn hàng</param>
        void Update(int orderId, string newStatus, int? userId);
    }
}
