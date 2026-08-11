using System.Text.Json;

namespace WebBanDoNgotV3.Services.Patterns.Adapter
{
    public class SePayWebhookAdapter : IPaymentGatewayAdapter
    {
        public PaymentNotificationModel AdaptWebhookData(object externalWebhookPayload)
        {
            try
            {
                var jsonString = externalWebhookPayload is string str ? str : JsonSerializer.Serialize(externalWebhookPayload);
                using var doc = JsonDocument.Parse(jsonString);
                var root = doc.RootElement;

                var content = root.TryGetProperty("content", out var cProp) ? cProp.GetString() ?? "" : "";
                var transferAmount = root.TryGetProperty("transferAmount", out var aProp) ? aProp.GetDecimal() : 0m;
                var referenceCode = root.TryGetProperty("referenceCode", out var rProp) ? rProp.GetString() ?? "" : "";
                var gateway = root.TryGetProperty("gateway", out var gProp) ? gProp.GetString() ?? "SePay" : "SePay";

                // Phân tích mã đơn hàng từ nội dung chuyển khoản (ví dụ: HD123 hoặc DH123)
                int orderId = 0;
                var digits = new string(content.Where(char.IsDigit).ToArray());
                if (!string.IsNullOrEmpty(digits))
                {
                    int.TryParse(digits, out orderId);
                }

                return new PaymentNotificationModel
                {
                    OrderId = orderId,
                    Amount = transferAmount,
                    TransactionCode = referenceCode,
                    BankName = gateway,
                    PaymentTime = DateTime.Now,
                    IsSuccess = transferAmount > 0
                };
            }
            catch
            {
                return new PaymentNotificationModel { IsSuccess = false };
            }
        }
    }
}
