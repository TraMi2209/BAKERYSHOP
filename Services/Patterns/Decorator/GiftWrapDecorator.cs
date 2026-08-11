namespace WebBanDoNgotV3.Services.Patterns.Decorator
{
    /// <summary>
    /// Decorator Pattern — Concrete Decorator:
    /// Bọc thêm phí đóng gói quà tặng lên tổng tiền đơn hàng.
    /// Có thể kết hợp với ShippingFeeDecorator:
    /// BaseOrderCalculator → ShippingFeeDecorator → GiftWrapDecorator
    /// </summary>
    public class GiftWrapDecorator : IOrderPriceCalculator
    {
        private readonly IOrderPriceCalculator _inner;
        private readonly decimal _giftWrapFee;

        public GiftWrapDecorator(IOrderPriceCalculator inner, decimal giftWrapFee = 15000m)
        {
            _inner = inner;
            _giftWrapFee = giftWrapFee;
        }

        public decimal CalculateTotal(decimal baseTotal)
        {
            return _inner.CalculateTotal(baseTotal) + _giftWrapFee;
        }

        public string GetDescription()
        {
            return $"{_inner.GetDescription()} + Đóng gói quà tặng ({_giftWrapFee:N0}đ)";
        }
    }
}
