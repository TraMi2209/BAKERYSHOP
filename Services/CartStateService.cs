using System;

namespace WebBanDoNgotV3.Services
{
    public class CartStateService
    {
        public event Action? OnChange;

        public void NotifyStateChanged()
        {
            OnChange?.Invoke();
        }
    }
}
