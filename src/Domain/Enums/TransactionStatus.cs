namespace Domain.Enums;

/// <summary>
/// Represents the status of a payment transaction
/// </summary>
public enum TransactionStatus
{
    Pending,
    Processing,
    Succeeded,
    Failed
}
