namespace StrukPaymentGateway.Application.DTOs;

/// <summary>
/// Standardized error response wrapper
/// </summary>
public class ErrorResponseDto
{
    /// <summary>
    /// Error details
    /// </summary>
    public ErrorDetails Error { get; set; } = new();
}

/// <summary>
/// Error details object
/// </summary>
public class ErrorDetails
{
    /// <summary>
    /// Error code (e.g., "invalid_request", "card_declined")
    /// </summary>
    public string Code { get; set; } = string.Empty;
    
    /// <summary>
    /// Human-readable error message
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Additional error details (validation errors, etc.)
    /// </summary>
    public Dictionary<string, string[]>? Details { get; set; }
}
