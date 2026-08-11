namespace WebBanDoNgotV3.Services.Patterns.Singleton
{
    /// <summary>
    /// Singleton Pattern: Đảm bảo chỉ có duy nhất 1 instance của OrderLoggerService
    /// trong toàn bộ vòng đời ứng dụng. Dùng để ghi log các sự kiện đơn hàng.
    /// </summary>
    public sealed class OrderLoggerService
    {
        // Lazy<T> đảm bảo thread-safe và chỉ khởi tạo khi cần
        private static readonly Lazy<OrderLoggerService> _instance = new(() => new OrderLoggerService());

        private readonly List<string> _logs = new();
        private readonly object _lock = new();

        // Constructor private → không ai có thể new OrderLoggerService() từ bên ngoài
        private OrderLoggerService() { }

        /// <summary>
        /// Điểm truy cập duy nhất (Global Access Point) tới Singleton instance.
        /// </summary>
        public static OrderLoggerService Instance => _instance.Value;

        /// <summary>
        /// Ghi log một sự kiện đơn hàng kèm timestamp.
        /// </summary>
        public void Log(string message)
        {
            lock (_lock)
            {
                var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                _logs.Add(logEntry);
                // Giới hạn tối đa 1000 log để tránh tràn bộ nhớ
                if (_logs.Count > 1000)
                {
                    _logs.RemoveAt(0);
                }
            }
        }

        /// <summary>
        /// Lấy toàn bộ log đã ghi (read-only).
        /// </summary>
        public IReadOnlyList<string> GetLogs()
        {
            lock (_lock)
            {
                return _logs.AsReadOnly();
            }
        }

        /// <summary>
        /// Lấy N log gần nhất.
        /// </summary>
        public IReadOnlyList<string> GetRecentLogs(int count)
        {
            lock (_lock)
            {
                return _logs.TakeLast(count).ToList().AsReadOnly();
            }
        }
    }
}
