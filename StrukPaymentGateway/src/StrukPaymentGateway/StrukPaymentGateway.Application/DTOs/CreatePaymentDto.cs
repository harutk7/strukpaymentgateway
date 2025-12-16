using System.ComponentModel.DataAnnotations;

namespace StrukPaymentGateway.Application.DTOs;

/// <summary>
/// DTO for creating a new payment transaction
/// </summary>
public class CreatePaymentDto
{
    /// <summary>
    /// Unique identifier for the customer (required)
    /// </summary>
    [Required(ErrorMessage = "Customer ID is required")]
    public string CustomerId { get; set; } = string.Empty;
    
    /// <summary>
    /// Customer email address (optional)
    /// </summary>
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string? CustomerEmail { get; set; }
    
    /// <summary>
    /// Payment amount (must be between 0.01 and 999999.99)
    /// </summary>
    [Required(ErrorMessage = "Amount is required")]
    [Range(0.01, 999999.99, ErrorMessage = "Amount must be between 0.01 and 999999.99")]
    public decimal Amount { get; set; }
    
    /// <summary>
    /// Currency code (default: USD, only USD supported in MVP)
    /// </summary>
    [StringLength(3, MinimumLength = 3, ErrorMessage = "Currency must be 3 characters")]
    public string Currency { get; set; } = "USD";
    
    /// <summary>
    /// Payment method type (CreditCard or DebitCard)
    /// </summary>
    [Required(ErrorMessage = "Payment method type is required")]
    public string PaymentMethodType { get; set; } = "CreditCard";
    
    /// <summary>
    /// Card number (16 digits, will be validated with [CreditCard] attribute)
    /// </summary>
    [Required(ErrorMessage = "Card number is required")]
    [CreditCard(ErrorMessage = "Invalid card number")]
    public string CardNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Card expiration month (1-12)
    /// </summary>
    [Required(ErrorMessage = "Card expiration month is required")]
    [Range(1, 12, ErrorMessage = "Month must be between 1 and 12")]
    public int CardExpMonth { get; set; }
    
    /// <summary>
    /// Card expiration year (2024-2099)
    /// </summary>
    [Required(ErrorMessage = "Card expiration year is required")]
    [Range(2024, 2099, ErrorMessage = "Year must be between 2024 and 2099")]
    public int CardExpYear { get; set; }
    
    /// <summary>
    /// Card CVV/CVC security code (3-4 digits)
    /// </summary>
    [Required(ErrorMessage = "Card CVV is required")]
    [StringLength(4, MinimumLength = 3, ErrorMessage = "CVV must be 3 or 4 digits")]
    [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must contain only digits")]
    public string CardCvv { get; set; } = string.Empty;
    
    /// <summary>
    /// Optional description for the payment
    /// </summary>
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }
}
