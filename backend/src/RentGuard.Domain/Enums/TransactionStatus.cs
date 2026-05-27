namespace RentGuard.Domain.Enums;

/// <summary>
/// Financial transaction lifecycle states.
/// </summary>
public enum TransactionStatus
{
    Pending = 1,
    Confirmed = 2,
    Completed = 3,
    Cancelled = 4,
    Refunded = 5,
    Failed = 6
}
