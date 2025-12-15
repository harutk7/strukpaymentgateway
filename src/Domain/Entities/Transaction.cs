using Domain.Enums;

namespace Domain.Entities;

/// <summary>
/// Represents a payment transaction in the system
/// </summary>
public class Transaction
{
    public string TransactionId { get; set; } = Guid.NewGuid().ToString("N");
    public string CustomerId { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public TransactionStatus Status { get; set; }
    public PaymentMethodType PaymentMethodType { get; set; }
    public string? CardLast4 { get; set; }
    public string? Description { get; set; }
    public string? MetadataJson { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    
    // Navigation property
    public ICollection<WebhookDelivery> WebhookDeliveries { get; set; } = new List<WebhookDelivery>();
}
