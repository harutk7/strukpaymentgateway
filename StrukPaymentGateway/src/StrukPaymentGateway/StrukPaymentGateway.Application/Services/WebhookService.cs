using System.Text;
using System.Text.Json;
using StrukPaymentGateway.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace StrukPaymentGateway.Application.Services;

/// <summary>
/// Webhook notification service implementation
/// </summary>
public class WebhookService : IWebhookService
{
    private readonly HttpClient _httpClient;
    private readonly DbContext _dbContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<WebhookService> _logger;
    private readonly bool _webhookEnabled;
    private readonly string _webhookUrl;

    public WebhookService(
        HttpClient httpClient,
        DbContext dbContext,
        IConfiguration configuration,
        ILogger<WebhookService> logger)
    {
        _httpClient = httpClient;
        _dbContext = dbContext;
        _configuration = configuration;
        _logger = logger;

        _webhookEnabled = configuration.GetValue<bool>("Webhook:Enabled");
        _webhookUrl = configuration.GetValue<string>("Webhook:Url") ?? string.Empty;

        var timeoutSeconds = configuration.GetValue<int>("Webhook:TimeoutSeconds", 10);
        _httpClient.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
    }

    /// <inheritdoc/>
    public async Task SendWebhookAsync(Transaction transaction, string eventType)
    {
        if (!_webhookEnabled || string.IsNullOrWhiteSpace(_webhookUrl))
        {
            _logger.LogDebug(
                "Webhook disabled or URL not configured. Skipping webhook for {EventType}",
                eventType);
            return;
        }

        _logger.LogInformation(
            "Sending webhook {EventType} for transaction {TransactionId} to {WebhookUrl}",
            eventType,
            transaction.TransactionId,
            _webhookUrl);

        var webhookDelivery = new WebhookDelivery
        {
            DeliveryId = Guid.NewGuid().ToString("N"),
            TransactionId = transaction.TransactionId,
            WebhookUrl = _webhookUrl,
            EventType = eventType,
            SentAt = DateTime.UtcNow
        };

        try
        {
            var payload = new
            {
                @event = eventType,
                transactionId = transaction.TransactionId,
                timestamp = DateTime.UtcNow,
                data = new
                {
                    transactionId = transaction.TransactionId,
                    status = transaction.Status.ToString(),
                    amount = transaction.Amount,
                    currency = transaction.Currency,
                    customerId = transaction.CustomerId,
                    customerEmail = transaction.CustomerEmail,
                    cardLast4 = transaction.CardLast4,
                    description = transaction.Description,
                    createdAt = transaction.CreatedAt,
                    completedAt = transaction.CompletedAt,
                    metadata = transaction.MetadataJson
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            webhookDelivery.PayloadJson = jsonPayload;

            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            // Add custom headers
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("X-Webhook-Event", eventType);
            _httpClient.DefaultRequestHeaders.Add("X-Webhook-Transaction-Id", transaction.TransactionId);
            _httpClient.DefaultRequestHeaders.Add("X-Webhook-Timestamp", DateTime.UtcNow.ToString("o"));

            var response = await _httpClient.PostAsync(_webhookUrl, content);

            webhookDelivery.ResponseStatus = (int)response.StatusCode;

            _logger.LogInformation(
                "Webhook {EventType} sent successfully with status {StatusCode} for transaction {TransactionId}",
                eventType,
                response.StatusCode,
                transaction.TransactionId);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send webhook {EventType} for transaction {TransactionId}",
                eventType,
                transaction.TransactionId);

            webhookDelivery.ResponseStatus = null; // Indicates delivery failure
        }
        finally
        {
            // Save webhook delivery record
            _dbContext.Set<WebhookDelivery>().Add(webhookDelivery);
            await _dbContext.SaveChangesAsync();
        }
    }

    /// <inheritdoc/>
    public async Task<List<WebhookDelivery>> GetWebhookDeliveriesAsync(string transactionId)
    {
        _logger.LogDebug(
            "Retrieving webhook deliveries for transaction {TransactionId}",
            transactionId);

        var deliveries = await _dbContext.Set<WebhookDelivery>()
            .Where(wd => wd.TransactionId == transactionId)
            .OrderBy(wd => wd.SentAt)
            .ToListAsync();

        _logger.LogDebug(
            "Found {Count} webhook deliveries for transaction {TransactionId}",
            deliveries.Count,
            transactionId);

        return deliveries;
    }
}
