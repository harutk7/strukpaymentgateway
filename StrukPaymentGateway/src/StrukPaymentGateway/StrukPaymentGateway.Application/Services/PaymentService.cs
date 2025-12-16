using StrukPaymentGateway.Application.DTOs;
using StrukPaymentGateway.Application.MockProviders;
using StrukPaymentGateway.Domain.Entities;
using StrukPaymentGateway.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace StrukPaymentGateway.Application.Services;

/// <summary>
/// Payment processing service implementation
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly DbContext _dbContext;
    private readonly IWebhookService _webhookService;
    private readonly MockPaymentProvider _mockProvider;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        DbContext dbContext,
        IWebhookService webhookService,
        MockPaymentProvider mockProvider,
        ILogger<PaymentService> logger)
    {
        _dbContext = dbContext;
        _webhookService = webhookService;
        _mockProvider = mockProvider;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<PaymentResponseDto> CreatePaymentAsync(CreatePaymentDto dto)
    {
        _logger.LogInformation(
            "Creating payment for customer {CustomerId}, amount: {Amount} {Currency}",
            dto.CustomerId, dto.Amount, dto.Currency);

        // Parse payment method type
        if (!Enum.TryParse<PaymentMethodType>(dto.PaymentMethodType, true, out var paymentMethodType))
        {
            paymentMethodType = PaymentMethodType.CreditCard;
        }

        // Extract card last 4 digits
        var cardLast4 = dto.CardNumber.Length >= 4
            ? dto.CardNumber.Substring(dto.CardNumber.Length - 4)
            : dto.CardNumber;

        // Create transaction in Pending status
        var transaction = new Transaction
        {
            TransactionId = Guid.NewGuid().ToString("N"),
            CustomerId = dto.CustomerId,
            CustomerEmail = dto.CustomerEmail,
            Amount = dto.Amount,
            Currency = dto.Currency,
            Status = TransactionStatus.Pending,
            PaymentMethodType = paymentMethodType,
            CardLast4 = cardLast4,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        // Save to database
        _dbContext.Set<Transaction>().Add(transaction);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            "Transaction created with ID: {TransactionId}, status: Pending",
            transaction.TransactionId);

        // Send payment.created webhook
        await _webhookService.SendWebhookAsync(transaction, "payment.created");

        // Update status to Processing
        transaction.Status = TransactionStatus.Processing;
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation(
            "Transaction {TransactionId} status updated to Processing",
            transaction.TransactionId);

        // Process payment with mock provider
        var result = await _mockProvider.ProcessPaymentAsync(
            dto.CardNumber,
            dto.Amount,
            dto.Currency);

        // Update transaction with result
        transaction.Status = result.Status;
        transaction.CompletedAt = DateTime.UtcNow;

        if (result.Status == TransactionStatus.Failed)
        {
            // Store failure metadata
            transaction.MetadataJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                decline_code = result.DeclineCode,
                decline_reason = result.DeclineReason,
                message = result.Message
            });

            _logger.LogWarning(
                "Payment FAILED for transaction {TransactionId}: {Reason} (Code: {Code})",
                transaction.TransactionId,
                result.Message,
                result.DeclineCode);
        }
        else
        {
            _logger.LogInformation(
                "Payment SUCCEEDED for transaction {TransactionId}",
                transaction.TransactionId);
        }

        await _dbContext.SaveChangesAsync();

        // Send success/failure webhook
        var webhookEvent = result.Status == TransactionStatus.Succeeded
            ? "payment.succeeded"
            : "payment.failed";
        await _webhookService.SendWebhookAsync(transaction, webhookEvent);

        return MapToDto(transaction);
    }

    /// <inheritdoc/>
    public async Task<PaymentResponseDto?> GetPaymentByIdAsync(string transactionId)
    {
        _logger.LogDebug("Retrieving payment with ID: {TransactionId}", transactionId);

        var transaction = await _dbContext.Set<Transaction>()
            .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

        if (transaction == null)
        {
            _logger.LogWarning("Payment not found: {TransactionId}", transactionId);
            return null;
        }

        return MapToDto(transaction);
    }

    /// <inheritdoc/>
    public async Task<TransactionListDto> GetPaymentsAsync(
        string? status = null,
        string? customerId = null,
        int page = 1,
        int pageSize = 50)
    {
        _logger.LogDebug(
            "Retrieving payments - Status: {Status}, CustomerId: {CustomerId}, Page: {Page}, PageSize: {PageSize}",
            status ?? "All", customerId ?? "All", page, pageSize);

        // Validate and cap page size
        pageSize = Math.Min(pageSize, 100);
        page = Math.Max(page, 1);

        var query = _dbContext.Set<Transaction>().AsQueryable();

        // Filter by status if provided
        if (!string.IsNullOrEmpty(status) && 
            Enum.TryParse<TransactionStatus>(status, true, out var statusEnum))
        {
            query = query.Where(t => t.Status == statusEnum);
        }

        // Filter by customer ID if provided
        if (!string.IsNullOrEmpty(customerId))
        {
            query = query.Where(t => t.CustomerId == customerId);
        }

        var total = await query.CountAsync();

        var transactions = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        _logger.LogInformation(
            "Retrieved {Count} transactions (Total: {Total}, Page: {Page}/{TotalPages})",
            transactions.Count,
            total,
            page,
            (int)Math.Ceiling((double)total / pageSize));

        return new TransactionListDto
        {
            Data = transactions.Select(MapToDto).ToList(),
            Total = total,
            Page = page,
            PageSize = pageSize
        };
    }

    /// <summary>
    /// Map Transaction entity to PaymentResponseDto
    /// </summary>
    private static PaymentResponseDto MapToDto(Transaction transaction)
    {
        return new PaymentResponseDto
        {
            TransactionId = transaction.TransactionId,
            Status = transaction.Status.ToString(),
            Amount = transaction.Amount,
            Currency = transaction.Currency,
            CustomerId = transaction.CustomerId,
            CustomerEmail = transaction.CustomerEmail,
            PaymentMethodType = transaction.PaymentMethodType.ToString(),
            CardLast4 = transaction.CardLast4,
            Description = transaction.Description,
            CreatedAt = transaction.CreatedAt,
            CompletedAt = transaction.CompletedAt,
            MetadataJson = transaction.MetadataJson
        };
    }
}
