namespace WebBanDoNgotV3.Services.Patterns.Decorator
{
    /// <summary>
    /// Decorator Pattern — Concrete Decorator:
    /// Bọc thêm phí vận chuyển lên tổng tiền đơn hàng.
    /// Ví dụ: BaseOrderCalculator → ShippingFeeDecorator → tổng tiền + phí ship.
    /// </summary>
    public class ShippingFeeDecorator : IOrderPriceCalculator
    {
        private readonly IOrderPriceCalculator _inner;
        private readonly decimal _shippingFee;

        public ShippingFeeDecorator(IOrderPriceCalculator inner, decimal shippingFee)
        {
            _inner = inner;
            _shippingFee = shippingFee;
        }

        public decimal CalculateTotal(decimal baseTotal)
        {
            // Gọi component bên trong trước, rồi cộng thêm phí ship
            return _inner.CalculateTotal(baseTotal) + _shippingFee;
        }

        public string GetDescription()
        {
            return $"{_inner.GetDescription()} + Phí vận chuyển ({_shippingFee:N0}đ)";
        }
    }
}
