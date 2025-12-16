using Domain.Entities;

namespace Domain.Tests.Entities;

public class WebhookDeliveryTests
{
    [Fact]
    public void WebhookDelivery_CreatesWithDefaultValues()
    {
        // Arrange & Act
        var webhookDelivery = new WebhookDelivery();

        // Assert
        Assert.NotNull(webhookDelivery.DeliveryId);
        Assert.NotEmpty(webhookDelivery.DeliveryId);
        Assert.Equal(string.Empty, webhookDelivery.TransactionId);
        Assert.Equal(string.Empty, webhookDelivery.WebhookUrl);
        Assert.Equal(string.Empty, webhookDelivery.EventType);
        Assert.Equal(string.Empty, webhookDelivery.PayloadJson);
        Assert.Null(webhookDelivery.ResponseStatus);
        Assert.NotEqual(default(DateTime), webhookDelivery.SentAt);
        Assert.Null(webhookDelivery.Transaction);
    }

    [Fact]
    public void WebhookDelivery_DeliveryId_IsUniqueGuid()
    {
        // Arrange & Act
        var webhook1 = new WebhookDelivery();
        var webhook2 = new WebhookDelivery();

        // Assert
        Assert.NotEqual(webhook1.DeliveryId, webhook2.DeliveryId);
        Assert.Equal(32, webhook1.DeliveryId.Length); // GUID without hyphens
    }

    [Fact]
    public void WebhookDelivery_CanSetAllProperties()
    {
        // Arrange
        var deliveryId = Guid.NewGuid().ToString("N");
        var transactionId = Guid.NewGuid().ToString("N");
        var webhookUrl = "https://example.com/webhook";
        var eventType = "payment.succeeded";
        var payloadJson = "{\"event\":\"payment.succeeded\"}";
        var responseStatus = 200;
        var sentAt = DateTime.UtcNow;
        var transaction = new Transaction { TransactionId = transactionId };

        // Act
        var webhookDelivery = new WebhookDelivery
        {
            DeliveryId = deliveryId,
            TransactionId = transactionId,
            WebhookUrl = webhookUrl,
            EventType = eventType,
            PayloadJson = payloadJson,
            ResponseStatus = responseStatus,
            SentAt = sentAt,
            Transaction = transaction
        };

        // Assert
        Assert.Equal(deliveryId, webhookDelivery.DeliveryId);
        Assert.Equal(transactionId, webhookDelivery.TransactionId);
        Assert.Equal(webhookUrl, webhookDelivery.WebhookUrl);
        Assert.Equal(eventType, webhookDelivery.EventType);
        Assert.Equal(payloadJson, webhookDelivery.PayloadJson);
        Assert.Equal(responseStatus, webhookDelivery.ResponseStatus);
        Assert.Equal(sentAt, webhookDelivery.SentAt);
        Assert.Equal(transaction, webhookDelivery.Transaction);
    }

    [Theory]
    [InlineData(200)]
    [InlineData(201)]
    [InlineData(400)]
    [InlineData(404)]
    [InlineData(500)]
    public void WebhookDelivery_ResponseStatus_CanBeSetToAnyHttpStatusCode(int statusCode)
    {
        // Arrange
        var webhookDelivery = new WebhookDelivery();

        // Act
        webhookDelivery.ResponseStatus = statusCode;

        // Assert
        Assert.Equal(statusCode, webhookDelivery.ResponseStatus);
    }

    [Theory]
    [InlineData("payment.created")]
    [InlineData("payment.succeeded")]
    [InlineData("payment.failed")]
    public void WebhookDelivery_EventType_CanBeSetToCommonEventTypes(string eventType)
    {
        // Arrange
        var webhookDelivery = new WebhookDelivery();

        // Act
        webhookDelivery.EventType = eventType;

        // Assert
        Assert.Equal(eventType, webhookDelivery.EventType);
    }

    [Fact]
    public void WebhookDelivery_SentAt_IsSetToCurrentTime()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow.AddSeconds(-1);

        // Act
        var webhookDelivery = new WebhookDelivery();
        var afterCreation = DateTime.UtcNow.AddSeconds(1);

        // Assert
        Assert.True(webhookDelivery.SentAt >= beforeCreation);
        Assert.True(webhookDelivery.SentAt <= afterCreation);
    }

    [Fact]
    public void WebhookDelivery_CanLinkToTransaction()
    {
        // Arrange
        var transaction = new Transaction { CustomerId = "cust_123" };
        var webhookDelivery = new WebhookDelivery
        {
            TransactionId = transaction.TransactionId
        };

        // Act
        webhookDelivery.Transaction = transaction;

        // Assert
        Assert.Equal(transaction, webhookDelivery.Transaction);
        Assert.Equal(transaction.TransactionId, webhookDelivery.TransactionId);
    }
}
