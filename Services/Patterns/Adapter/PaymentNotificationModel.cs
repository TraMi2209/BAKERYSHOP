namespace WebBanDoNgotV3.Services.Patterns.Adapter
{
    public class PaymentNotificationModel
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionCode { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public DateTime PaymentTime { get; set; }
        public bool IsSuccess { get; set; }
    }
}
