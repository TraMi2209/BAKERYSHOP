namespace WebBanDoNgotV3.Services.Patterns.Decorator
{
    /// <summary>
    /// Decorator Pattern — Concrete Component (Component gốc):
    /// Trả về giá gốc của đơn hàng, không có phí phụ trội nào.
    /// Đây là "lớp nền" mà các Decorator sẽ bọc thêm lên trên.
    /// </summary>
    public class BaseOrderCalculator : IOrderPriceCalculator
    {
        public decimal CalculateTotal(decimal baseTotal)
        {
            return baseTotal;
        }

        public string GetDescription()
        {
            return "Tổng tiền sản phẩm";
        }
    }
}
