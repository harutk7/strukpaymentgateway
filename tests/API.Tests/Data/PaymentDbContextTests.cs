using API.Data;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace API.Tests.Data;

public class PaymentDbContextTests : IDisposable
{
    private readonly PaymentDbContext _context;

    public PaymentDbContextTests()
    {
        var options = new DbContextOptionsBuilder<PaymentDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PaymentDbContext(options);
    }

    public void Dispose()
    {
        _context?.Dispose();
    }

    [Fact]
    public void PaymentDbContext_CanBeCreated()
    {
        // Assert
        Assert.NotNull(_context);
        Assert.NotNull(_context.Transactions);
        Assert.NotNull(_context.WebhookDeliveries);
    }

    [Fact]
    public async Task PaymentDbContext_CanAddTransaction()
    {
        // Arrange
        var transaction = new Transaction
        {
            CustomerId = "cust_123",
            CustomerEmail = "test@example.com",
            Amount = 100.50m,
            Currency = "USD",
            Status = TransactionStatus.Pending,
            PaymentMethodType = PaymentMethodType.CreditCard,
            CardLast4 = "4242"
        };

        // Act
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        // Assert
        var savedTransaction = await _context.Transactions.FindAsync(transaction.TransactionId);
        Assert.NotNull(savedTransaction);
        Assert.Equal("cust_123", savedTransaction.CustomerId);
        Assert.Equal(100.50m, savedTransaction.Amount);
    }

    [Fact]
    public async Task PaymentDbContext_CanQueryTransactionsByCustomerId()
    {
        // Arrange
        var customerId = "cust_456";
        var transaction1 = new Transaction { CustomerId = customerId, Amount = 50m };
        var transaction2 = new Transaction { CustomerId = customerId, Amount = 75m };
        var transaction3 = new Transaction { CustomerId = "other_customer", Amount = 100m };

        _context.Transactions.AddRange(transaction1, transaction2, transaction3);
        await _context.SaveChangesAsync();

        // Act
        var results = await _context.Transactions
            .Where(t => t.CustomerId == customerId)
            .ToListAsync();

        // Assert
        Assert.Equal(2, results.Count);
        Assert.All(results, t => Assert.Equal(customerId, t.CustomerId));
    }

    [Fact]
    public async Task PaymentDbContext_CanUpdateTransaction()
    {
        // Arrange
        var transaction = new Transaction
        {
            CustomerId = "cust_789",
            Amount = 200m,
            Status = TransactionStatus.Pending
        };
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        // Act
        transaction.Status = TransactionStatus.Succeeded;
        transaction.CompletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Assert
        var updatedTransaction = await _context.Transactions.FindAsync(transaction.TransactionId);
        Assert.NotNull(updatedTransaction);
        Assert.Equal(TransactionStatus.Succeeded, updatedTransaction.Status);
        Assert.NotNull(updatedTransaction.CompletedAt);
    }

    [Fact]
    public async Task PaymentDbContext_CanAddWebhookDelivery()
    {
        // Arrange
        var transaction = new Transaction { CustomerId = "cust_webhook", Amount = 150m };
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        var webhook = new WebhookDelivery
        {
            TransactionId = transaction.TransactionId,
            WebhookUrl = "https://example.com/webhook",
            EventType = "payment.created",
            PayloadJson = "{\"event\":\"payment.created\"}",
            ResponseStatus = 200
        };

        // Act
        _context.WebhookDeliveries.Add(webhook);
        await _context.SaveChangesAsync();

        // Assert
        var savedWebhook = await _context.WebhookDeliveries.FindAsync(webhook.DeliveryId);
        Assert.NotNull(savedWebhook);
        Assert.Equal(transaction.TransactionId, savedWebhook.TransactionId);
        Assert.Equal("payment.created", savedWebhook.EventType);
    }

    [Fact]
    public async Task PaymentDbContext_WebhookDeliveryHasRelationshipWithTransaction()
    {
        // Arrange
        var transaction = new Transaction { CustomerId = "cust_rel", Amount = 100m };
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        var webhook = new WebhookDelivery
        {
            TransactionId = transaction.TransactionId,
            WebhookUrl = "https://example.com/webhook",
            EventType = "payment.succeeded",
            PayloadJson = "{}"
        };
        _context.WebhookDeliveries.Add(webhook);
        await _context.SaveChangesAsync();

        // Act
        var loadedTransaction = await _context.Transactions
            .Include(t => t.WebhookDeliveries)
            .FirstAsync(t => t.TransactionId == transaction.TransactionId);

        // Assert
        Assert.NotNull(loadedTransaction);
        Assert.Single(loadedTransaction.WebhookDeliveries);
        Assert.Equal(webhook.DeliveryId, loadedTransaction.WebhookDeliveries.First().DeliveryId);
    }

    [Fact]
    public async Task PaymentDbContext_CascadeDeleteWebhooksWhenTransactionDeleted()
    {
        // Arrange
        var transaction = new Transaction { CustomerId = "cust_cascade", Amount = 100m };
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        var webhook1 = new WebhookDelivery
        {
            TransactionId = transaction.TransactionId,
            WebhookUrl = "https://example.com/webhook1",
            EventType = "payment.created",
            PayloadJson = "{}"
        };
        var webhook2 = new WebhookDelivery
        {
            TransactionId = transaction.TransactionId,
            WebhookUrl = "https://example.com/webhook2",
            EventType = "payment.succeeded",
            PayloadJson = "{}"
        };
        _context.WebhookDeliveries.AddRange(webhook1, webhook2);
        await _context.SaveChangesAsync();

        // Act
        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();

        // Assert
        var webhooksCount = await _context.WebhookDeliveries.CountAsync();
        Assert.Equal(0, webhooksCount);
    }

    [Fact]
    public async Task PaymentDbContext_CanQueryTransactionsByStatus()
    {
        // Arrange
        _context.Transactions.AddRange(
            new Transaction { CustomerId = "c1", Amount = 100m, Status = TransactionStatus.Succeeded },
            new Transaction { CustomerId = "c2", Amount = 200m, Status = TransactionStatus.Succeeded },
            new Transaction { CustomerId = "c3", Amount = 300m, Status = TransactionStatus.Failed }
        );
        await _context.SaveChangesAsync();

        // Act
        var succeededTransactions = await _context.Transactions
            .Where(t => t.Status == TransactionStatus.Succeeded)
            .ToListAsync();

        // Assert
        Assert.Equal(2, succeededTransactions.Count);
        Assert.All(succeededTransactions, t => Assert.Equal(TransactionStatus.Succeeded, t.Status));
    }

    [Fact]
    public async Task PaymentDbContext_CanQueryTransactionsByDateRange()
    {
        // Arrange
        var yesterday = DateTime.UtcNow.AddDays(-1);
        var tomorrow = DateTime.UtcNow.AddDays(1);

        var oldTransaction = new Transaction
        {
            CustomerId = "c_old",
            Amount = 100m,
            CreatedAt = DateTime.UtcNow.AddDays(-2)
        };
        var recentTransaction = new Transaction
        {
            CustomerId = "c_recent",
            Amount = 200m,
            CreatedAt = DateTime.UtcNow
        };

        _context.Transactions.AddRange(oldTransaction, recentTransaction);
        await _context.SaveChangesAsync();

        // Act
        var recentTransactions = await _context.Transactions
            .Where(t => t.CreatedAt >= yesterday && t.CreatedAt <= tomorrow)
            .ToListAsync();

        // Assert
        Assert.Single(recentTransactions);
        Assert.Equal("c_recent", recentTransactions.First().CustomerId);
    }

    [Fact]
    public async Task PaymentDbContext_TransactionAmountStoredWithCorrectPrecision()
    {
        // Arrange
        var transaction = new Transaction
        {
            CustomerId = "c_precision",
            Amount = 123.45m,
            Currency = "USD"
        };

        // Act
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        // Assert
        var savedTransaction = await _context.Transactions.FindAsync(transaction.TransactionId);
        Assert.NotNull(savedTransaction);
        Assert.Equal(123.45m, savedTransaction.Amount);
    }

    [Fact]
    public async Task PaymentDbContext_CanQueryByCustomerEmail()
    {
        // Arrange
        var email = "customer@example.com";
        var transaction = new Transaction
        {
            CustomerId = "c_email",
            CustomerEmail = email,
            Amount = 100m
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        // Act
        var results = await _context.Transactions
            .Where(t => t.CustomerEmail == email)
            .ToListAsync();

        // Assert
        Assert.Single(results);
        Assert.Equal(email, results.First().CustomerEmail);
    }
}
