namespace Booking.Domain.Events;

public interface IDomainEventPublisher
{
    /// <summary>
    /// Publishes a domain event.
    /// </summary>
    /// <typeparam name="T">The type of domain event, implementing <see cref="IDomainEvent"/>.</typeparam>
    /// <param name="domainEvent">The domain event instance to publish.</param>
    /// <returns>A completed task.</returns>
    /// <remarks>
    /// In a real implementation, this method would publish the event to an event bus
    /// or message broker. For now, it logs the event details as a proof of concept.
    /// </remarks>
    Task PublishAsync<T>(T domainEvent) where T : IDomainEvent;
}
