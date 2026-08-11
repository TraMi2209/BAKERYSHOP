namespace WebBanDoNgotV3.Services.Patterns.Observer
{
    /// <summary>
    /// Observer Pattern — Subject (Chủ thể):
    /// Quản lý danh sách các Observer và thông báo cho tất cả khi có sự kiện.
    /// </summary>
    public class OrderSubject
    {
        private readonly List<IOrderObserver> _observers = new();

        /// <summary>
        /// Đăng ký một observer mới để nhận thông báo.
        /// </summary>
        public void Attach(IOrderObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
            }
        }

        /// <summary>
        /// Hủy đăng ký một observer, không nhận thông báo nữa.
        /// </summary>
        public void Detach(IOrderObserver observer)
        {
            _observers.Remove(observer);
        }

        /// <summary>
        /// Thông báo cho tất cả observer đã đăng ký khi đơn hàng thay đổi trạng thái.
        /// </summary>
        public void Notify(int orderId, string newStatus, int? userId)
        {
            foreach (var observer in _observers)
            {
                observer.Update(orderId, newStatus, userId);
            }
        }
    }
}
