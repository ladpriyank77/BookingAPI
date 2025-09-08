using Booking.Domain.Events;
using Microsoft.Extensions.Logging;

namespace Booking.Infrastructure.Events;

public class InMemoryDomainEventPublisher : IDomainEventPublisher
{
    #region Filed 

    private readonly ILogger<InMemoryDomainEventPublisher> _logger;

    #endregion

    #region Ctor

    public InMemoryDomainEventPublisher(ILogger<InMemoryDomainEventPublisher> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #endregion

    #region Method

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
    public Task PublishAsync<T>(T domainEvent) where T : IDomainEvent
    {
        _logger.LogInformation("Domain event published: {EventType} with ID {EventId} at {OccurredOn}", 
            typeof(T).Name, domainEvent.Id, domainEvent.OccurredOn);
        
        // In a real implementation, this would publish to an event bus
        // For now, we just log it as proof of concept
        
        return Task.CompletedTask;
    }

    #endregion
}
