namespace StrukPaymentGateway.Application.DTOs;

/// <summary>
/// DTO for payment transaction response
/// </summary>
public class PaymentResponseDto
{
    /// <summary>
    /// Unique transaction identifier
    /// </summary>
    public string TransactionId { get; set; } = string.Empty;
    
    /// <summary>
    /// Transaction status (Pending, Processing, Succeeded, Failed)
    /// </summary>
    public string Status { get; set; } = string.Empty;
    
    /// <summary>
    /// Payment amount
    /// </summary>
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Currency code (USD)
    /// </summary>
    public string Currency { get; set; } = string.Empty;
    
    /// <summary>
    /// Customer identifier
    /// </summary>
    public string CustomerId { get; set; } = string.Empty;
    
    /// <summary>
    /// Customer email address
    /// </summary>
    public string? CustomerEmail { get; set; }
    
    /// <summary>
    /// Payment method type (CreditCard, DebitCard)
    /// </summary>
    public string PaymentMethodType { get; set; } = string.Empty;
    
    /// <summary>
    /// Last 4 digits of card number
    /// </summary>
    public string? CardLast4 { get; set; }
    
    /// <summary>
    /// Payment description
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Transaction creation timestamp (UTC)
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Transaction completion timestamp (UTC)
    /// </summary>
    public DateTime? CompletedAt { get; set; }
    
    /// <summary>
    /// Additional metadata (only populated on failures - contains decline codes/reasons)
    /// </summary>
    public string? MetadataJson { get; set; }
}
