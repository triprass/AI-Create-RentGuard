using MediatR;

namespace RentGuard.Domain.Common;

/// <summary>
/// Marker interface for domain events.
/// Implements MediatR INotification for event dispatching.
/// </summary>
public interface IDomainEvent : INotification
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}
