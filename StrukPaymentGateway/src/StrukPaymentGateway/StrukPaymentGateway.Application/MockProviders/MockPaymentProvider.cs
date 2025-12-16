using StrukPaymentGateway.Domain.Enums;

namespace StrukPaymentGateway.Application.MockProviders;

/// <summary>
/// Mock payment provider that simulates payment processing
/// Used for testing without real payment gateway integration
/// </summary>
public class MockPaymentProvider
{
    private readonly Random _random = new();
    private readonly int _minDelayMs;
    private readonly int _maxDelayMs;
    private readonly double _failureRate;
    private readonly bool _simulateDelay;

    /// <summary>
    /// Initialize mock payment provider with configuration
    /// </summary>
    /// <param name="simulateDelay">Whether to simulate processing delay</param>
    /// <param name="minDelayMs">Minimum delay in milliseconds</param>
    /// <param name="maxDelayMs">Maximum delay in milliseconds</param>
    /// <param name="failureRate">Probability of random failures (0.0 to 1.0)</param>
    public MockPaymentProvider(
        bool simulateDelay = true,
        int minDelayMs = 500,
        int maxDelayMs = 1500,
        double failureRate = 0.1)
    {
        _simulateDelay = simulateDelay;
        _minDelayMs = minDelayMs;
        _maxDelayMs = maxDelayMs;
        _failureRate = failureRate;
    }

    /// <summary>
    /// Process a payment asynchronously with mock provider
    /// </summary>
    /// <param name="cardNumber">Card number (last 4 digits used for test rules)</param>
    /// <param name="amount">Payment amount</param>
    /// <param name="currency">Currency code</param>
    /// <returns>Payment result with status and error details</returns>
    public async Task<PaymentResult> ProcessPaymentAsync(
        string cardNumber,
        decimal amount,
        string currency)
    {
        // Simulate processing delay
        if (_simulateDelay)
        {
            var delay = _random.Next(_minDelayMs, _maxDelayMs);
            await Task.Delay(delay);
        }

        // Get last 4 digits of card
        var cardLast4 = cardNumber.Length >= 4 
            ? cardNumber.Substring(cardNumber.Length - 4) 
            : cardNumber;

        // Determine success or failure based on rules
        var result = DeterminePaymentOutcome(cardLast4, amount);

        return result;
    }

    /// <summary>
    /// Determine payment outcome based on test card rules
    /// </summary>
    private PaymentResult DeterminePaymentOutcome(string cardLast4, decimal amount)
    {
        // RULE 1: Test card 4242 always succeeds
        if (cardLast4 == "4242")
        {
            return new PaymentResult
            {
                Status = TransactionStatus.Succeeded,
                Message = "Payment processed successfully"
            };
        }

        // RULE 2: Test card ending in 0002 - card declined
        if (cardLast4 == "0002")
        {
            return new PaymentResult
            {
                Status = TransactionStatus.Failed,
                Message = "Your card was declined",
                DeclineCode = "card_declined",
                DeclineReason = "generic_decline"
            };
        }

        // RULE 3: Test card ending in 0019 - insufficient funds
        if (cardLast4 == "0019")
        {
            return new PaymentResult
            {
                Status = TransactionStatus.Failed,
                Message = "Your card has insufficient funds",
                DeclineCode = "insufficient_funds",
                DeclineReason = "insufficient_funds"
            };
        }

        // RULE 4: High amounts (>= $5000) always fail
        if (amount >= 5000)
        {
            return new PaymentResult
            {
                Status = TransactionStatus.Failed,
                Message = "Amount exceeds maximum transaction limit",
                DeclineCode = "amount_too_high",
                DeclineReason = "amount_limit_exceeded"
            };
        }

        // RULE 5: Low amounts (< $1000) always succeed
        if (amount < 1000)
        {
            return new PaymentResult
            {
                Status = TransactionStatus.Succeeded,
                Message = "Payment processed successfully"
            };
        }

        // RULE 6: Random failure based on configured failure rate
        var shouldFail = _random.NextDouble() < _failureRate;
        if (shouldFail)
        {
            var failureReasons = new[]
            {
                ("card_declined", "do_not_honor", "Your card was declined"),
                ("expired_card", "expired_card", "Your card has expired"),
                ("insufficient_funds", "insufficient_funds", "Your card has insufficient funds"),
                ("invalid_account", "invalid_account", "The card account is invalid")
            };

            var (code, reason, message) = failureReasons[_random.Next(failureReasons.Length)];

            return new PaymentResult
            {
                Status = TransactionStatus.Failed,
                Message = message,
                DeclineCode = code,
                DeclineReason = reason
            };
        }

        // RULE 7: Default - Success
        return new PaymentResult
        {
            Status = TransactionStatus.Succeeded,
            Message = "Payment processed successfully"
        };
    }
}

/// <summary>
/// Payment processing result from mock provider
/// </summary>
public class PaymentResult
{
    /// <summary>
    /// Transaction status (Succeeded or Failed)
    /// </summary>
    public TransactionStatus Status { get; set; }
    
    /// <summary>
    /// Result message
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Decline code (only for failed transactions)
    /// </summary>
    public string? DeclineCode { get; set; }
    
    /// <summary>
    /// Decline reason (only for failed transactions)
    /// </summary>
    public string? DeclineReason { get; set; }
}
