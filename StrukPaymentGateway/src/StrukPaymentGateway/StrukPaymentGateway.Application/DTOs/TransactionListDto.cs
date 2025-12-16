namespace StrukPaymentGateway.Application.DTOs;

/// <summary>
/// DTO for paginated transaction list response
/// </summary>
public class TransactionListDto
{
    /// <summary>
    /// List of transactions
    /// </summary>
    public List<PaymentResponseDto> Data { get; set; } = new();
    
    /// <summary>
    /// Total number of transactions (across all pages)
    /// </summary>
    public int Total { get; set; }
    
    /// <summary>
    /// Current page number (1-based)
    /// </summary>
    public int Page { get; set; }
    
    /// <summary>
    /// Number of items per page
    /// </summary>
    public int PageSize { get; set; }
    
    /// <summary>
    /// Total number of pages
    /// </summary>
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)Total / PageSize) : 0;
    
    /// <summary>
    /// Whether there is a next page
    /// </summary>
    public bool HasNextPage => Page < TotalPages;
    
    /// <summary>
    /// Whether there is a previous page
    /// </summary>
    public bool HasPreviousPage => Page > 1;
}
