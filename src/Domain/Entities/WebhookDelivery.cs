namespace Domain.Entities;

/// <summary>
/// Represents a webhook delivery attempt for a transaction event
/// </summary>
public class WebhookDelivery
{
    public string DeliveryId { get; set; } = Guid.NewGuid().ToString("N");
    public string TransactionId { get; set; } = string.Empty;
    public string WebhookUrl { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public int? ResponseStatus { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public Transaction? Transaction { get; set; }
}
