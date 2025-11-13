using WebHotalApi.DTOs;

namespace WebHotalApi.Services
{
    public interface IStripeService
    {
        Task<(string Url, string SessionId)> CreatePaymentSessionAsync(StripeSessionDto dto, string userId);
        Task HandleStripeWebhookAsync(string json, string signature);
        Task<bool> VerifyPaymentAsync(string sessionId);
    }
}
