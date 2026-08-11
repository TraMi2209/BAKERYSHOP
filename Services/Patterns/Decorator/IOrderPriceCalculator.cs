namespace WebBanDoNgotV3.Services.Patterns.Decorator
{
    /// <summary>
    /// Decorator Pattern — Component Interface:
    /// Định nghĩa interface chung cho việc tính tổng tiền đơn hàng.
    /// Cả component gốc và các decorator đều implement interface này.
    /// </summary>
    public interface IOrderPriceCalculator
    {
        /// <summary>
        /// Tính tổng tiền đơn hàng (có thể bao gồm các phí phụ trội).
        /// </summary>
        decimal CalculateTotal(decimal baseTotal);

        /// <summary>
        /// Mô tả chi tiết cách tính (để hiển thị cho khách hàng).
        /// </summary>
        string GetDescription();
    }
}
