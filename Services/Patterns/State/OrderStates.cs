namespace WebBanDoNgotV3.Services.Patterns.State
{
    public class PendingOrderState : IOrderState
    {
        public string GetStatusName() => "Chờ xác nhận";
        public bool CanConfirm() => true;
        public bool CanShip() => false;
        public bool CanCancel() => true;

        public void Confirm(OrderContext context) => context.SetState(new PaidOrderState());
        public void Ship(OrderContext context) => throw new InvalidOperationException("Đơn hàng chưa thanh toán/xác nhận, không thể giao hàng!");
        public void Cancel(OrderContext context) => context.SetState(new CancelledOrderState());
    }

    public class PaidOrderState : IOrderState
    {
        public string GetStatusName() => "Đã thanh toán";
        public bool CanConfirm() => false;
        public bool CanShip() => true;
        public bool CanCancel() => true;

        public void Confirm(OrderContext context) => throw new InvalidOperationException("Đơn hàng đã thanh toán trước đó!");
        public void Ship(OrderContext context) => context.SetState(new ShippingOrderState());
        public void Cancel(OrderContext context) => context.SetState(new CancelledOrderState());
    }

    public class ShippingOrderState : IOrderState
    {
        public string GetStatusName() => "Đang giao hàng";
        public bool CanConfirm() => false;
        public bool CanShip() => false;
        public bool CanCancel() => false;

        public void Confirm(OrderContext context) => throw new InvalidOperationException("Đơn hàng đang trong quá trình giao!");
        public void Ship(OrderContext context) => context.SetState(new CompletedOrderState());
        public void Cancel(OrderContext context) => throw new InvalidOperationException("Đơn hàng đang trên đường giao, không thể hủy!");
    }

    public class CompletedOrderState : IOrderState
    {
        public string GetStatusName() => "Đã giao thành công";
        public bool CanConfirm() => false;
        public bool CanShip() => false;
        public bool CanCancel() => false;

        public void Confirm(OrderContext context) => throw new InvalidOperationException("Đơn hàng đã hoàn thành!");
        public void Ship(OrderContext context) => throw new InvalidOperationException("Đơn hàng đã hoàn thành!");
        public void Cancel(OrderContext context) => throw new InvalidOperationException("Đơn hàng đã hoàn thành, không thể hủy!");
    }

    public class CancelledOrderState : IOrderState
    {
        public string GetStatusName() => "Đã hủy";
        public bool CanConfirm() => false;
        public bool CanShip() => false;
        public bool CanCancel() => false;

        public void Confirm(OrderContext context) => throw new InvalidOperationException("Đơn hàng đã bị hủy!");
        public void Ship(OrderContext context) => throw new InvalidOperationException("Đơn hàng đã bị hủy!");
        public void Cancel(OrderContext context) => throw new InvalidOperationException("Đơn hàng đã bị hủy!");
    }
}
