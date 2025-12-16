using StrukPaymentGateway.Application.DTOs;

namespace StrukPaymentGateway.Application.Services;

/// <summary>
/// Interface for payment processing service
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Create a new payment transaction
    /// </summary>
    /// <param name="dto">Payment details</param>
    /// <returns>Payment response with transaction details</returns>
    Task<PaymentResponseDto> CreatePaymentAsync(CreatePaymentDto dto);
    
    /// <summary>
    /// Get payment transaction by ID
    /// </summary>
    /// <param name="transactionId">Transaction identifier</param>
    /// <returns>Payment response or null if not found</returns>
    Task<PaymentResponseDto?> GetPaymentByIdAsync(string transactionId);
    
    /// <summary>
    /// Get list of payments with optional filtering and pagination
    /// </summary>
    /// <param name="status">Optional status filter (Pending, Processing, Succeeded, Failed)</param>
    /// <param name="customerId">Optional customer ID filter</param>
    /// <param name="page">Page number (1-based, default: 1)</param>
    /// <param name="pageSize">Items per page (default: 50, max: 100)</param>
    /// <returns>Paginated list of transactions</returns>
    Task<TransactionListDto> GetPaymentsAsync(
        string? status = null, 
        string? customerId = null,
        int page = 1, 
        int pageSize = 50);
}
