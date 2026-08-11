namespace WebBanDoNgotV3.Services.Patterns.Adapter
{
    public interface IPaymentGatewayAdapter
    {
        PaymentNotificationModel AdaptWebhookData(object externalWebhookPayload);
    }
}
