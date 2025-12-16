using Domain.Entities;
using Domain.Enums;

namespace Domain.Tests.Entities;

public class TransactionTests
{
    [Fact]
    public void Transaction_CreatesWithDefaultValues()
    {
        // Arrange & Act
        var transaction = new Transaction();

        // Assert
        Assert.NotNull(transaction.TransactionId);
        Assert.NotEmpty(transaction.TransactionId);
        Assert.Equal(string.Empty, transaction.CustomerId);
        Assert.Equal("USD", transaction.Currency);
        Assert.Equal(default(TransactionStatus), transaction.Status);
        Assert.NotEqual(default(DateTime), transaction.CreatedAt);
        Assert.Null(transaction.CompletedAt);
        Assert.Empty(transaction.WebhookDeliveries);
    }

    [Fact]
    public void Transaction_TransactionId_IsUniqueGuid()
    {
        // Arrange & Act
        var transaction1 = new Transaction();
        var transaction2 = new Transaction();

        // Assert
        Assert.NotEqual(transaction1.TransactionId, transaction2.TransactionId);
        Assert.Equal(32, transaction1.TransactionId.Length); // GUID without hyphens
    }

    [Fact]
    public void Transaction_CanSetAllProperties()
    {
        // Arrange
        var transactionId = Guid.NewGuid().ToString("N");
        var customerId = "cust_123";
        var customerEmail = "test@example.com";
        var amount = 100.50m;
        var currency = "EUR";
        var status = TransactionStatus.Succeeded;
        var paymentMethodType = PaymentMethodType.CreditCard;
        var cardLast4 = "4242";
        var description = "Test payment";
        var metadataJson = "{\"key\":\"value\"}";
        var createdAt = DateTime.UtcNow.AddHours(-1);
        var completedAt = DateTime.UtcNow;

        // Act
        var transaction = new Transaction
        {
            TransactionId = transactionId,
            CustomerId = customerId,
            CustomerEmail = customerEmail,
            Amount = amount,
            Currency = currency,
            Status = status,
            PaymentMethodType = paymentMethodType,
            CardLast4 = cardLast4,
            Description = description,
            MetadataJson = metadataJson,
            CreatedAt = createdAt,
            CompletedAt = completedAt
        };

        // Assert
        Assert.Equal(transactionId, transaction.TransactionId);
        Assert.Equal(customerId, transaction.CustomerId);
        Assert.Equal(customerEmail, transaction.CustomerEmail);
        Assert.Equal(amount, transaction.Amount);
        Assert.Equal(currency, transaction.Currency);
        Assert.Equal(status, transaction.Status);
        Assert.Equal(paymentMethodType, transaction.PaymentMethodType);
        Assert.Equal(cardLast4, transaction.CardLast4);
        Assert.Equal(description, transaction.Description);
        Assert.Equal(metadataJson, transaction.MetadataJson);
        Assert.Equal(createdAt, transaction.CreatedAt);
        Assert.Equal(completedAt, transaction.CompletedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.01)]
    [InlineData(10.50)]
    [InlineData(999999.99)]
    public void Transaction_Amount_CanBeSetToValidValues(decimal amount)
    {
        // Arrange
        var transaction = new Transaction();

        // Act
        transaction.Amount = amount;

        // Assert
        Assert.Equal(amount, transaction.Amount);
    }

    [Theory]
    [InlineData(TransactionStatus.Pending)]
    [InlineData(TransactionStatus.Processing)]
    [InlineData(TransactionStatus.Succeeded)]
    [InlineData(TransactionStatus.Failed)]
    public void Transaction_Status_CanBeSetToAllValues(TransactionStatus status)
    {
        // Arrange
        var transaction = new Transaction();

        // Act
        transaction.Status = status;

        // Assert
        Assert.Equal(status, transaction.Status);
    }

    [Theory]
    [InlineData(PaymentMethodType.CreditCard)]
    [InlineData(PaymentMethodType.DebitCard)]
    public void Transaction_PaymentMethodType_CanBeSetToAllValues(PaymentMethodType paymentMethodType)
    {
        // Arrange
        var transaction = new Transaction();

        // Act
        transaction.PaymentMethodType = paymentMethodType;

        // Assert
        Assert.Equal(paymentMethodType, transaction.PaymentMethodType);
    }

    [Fact]
    public void Transaction_WebhookDeliveries_CanBePopulated()
    {
        // Arrange
        var transaction = new Transaction();
        var webhook1 = new WebhookDelivery { TransactionId = transaction.TransactionId };
        var webhook2 = new WebhookDelivery { TransactionId = transaction.TransactionId };

        // Act
        transaction.WebhookDeliveries.Add(webhook1);
        transaction.WebhookDeliveries.Add(webhook2);

        // Assert
        Assert.Equal(2, transaction.WebhookDeliveries.Count);
        Assert.Contains(webhook1, transaction.WebhookDeliveries);
        Assert.Contains(webhook2, transaction.WebhookDeliveries);
    }

    [Fact]
    public void Transaction_CreatedAt_IsSetToCurrentTime()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow.AddSeconds(-1);

        // Act
        var transaction = new Transaction();
        var afterCreation = DateTime.UtcNow.AddSeconds(1);

        // Assert
        Assert.True(transaction.CreatedAt >= beforeCreation);
        Assert.True(transaction.CreatedAt <= afterCreation);
    }
}
