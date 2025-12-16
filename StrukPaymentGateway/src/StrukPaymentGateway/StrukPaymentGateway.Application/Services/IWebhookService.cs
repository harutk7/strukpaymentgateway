using StrukPaymentGateway.Domain.Entities;

namespace StrukPaymentGateway.Application.Services;

/// <summary>
/// Interface for webhook notification service
/// </summary>
public interface IWebhookService
{
    /// <summary>
    /// Send webhook notification for a transaction event
    /// </summary>
    /// <param name="transaction">Transaction entity</param>
    /// <param name="eventType">Event type (e.g., "payment.created", "payment.succeeded", "payment.failed")</param>
    /// <returns>Task representing the async operation</returns>
    Task SendWebhookAsync(Transaction transaction, string eventType);
    
    /// <summary>
    /// Get webhook delivery history for a transaction
    /// </summary>
    /// <param name="transactionId">Transaction identifier</param>
    /// <returns>List of webhook deliveries</returns>
    Task<List<WebhookDelivery>> GetWebhookDeliveriesAsync(string transactionId);
}
