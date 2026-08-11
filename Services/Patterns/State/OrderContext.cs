namespace WebBanDoNgotV3.Services.Patterns.State
{
    public class OrderContext
    {
        private IOrderState _currentState;

        public OrderContext(IOrderState initialState)
        {
            _currentState = initialState;
        }

        public void SetState(IOrderState state)
        {
            _currentState = state;
        }

        public string GetStatusName() => _currentState.GetStatusName();
        public bool CanConfirm() => _currentState.CanConfirm();
        public bool CanShip() => _currentState.CanShip();
        public bool CanCancel() => _currentState.CanCancel();

        public void Confirm() => _currentState.Confirm(this);
        public void Ship() => _currentState.Ship(this);
        public void Cancel() => _currentState.Cancel(this);
    }
}
