namespace WebBanDoNgotV3.Services.Patterns.State
{
    public interface IOrderState
    {
        string GetStatusName();
        bool CanConfirm();
        bool CanShip();
        bool CanCancel();
        void Confirm(OrderContext context);
        void Ship(OrderContext context);
        void Cancel(OrderContext context);
    }
}
