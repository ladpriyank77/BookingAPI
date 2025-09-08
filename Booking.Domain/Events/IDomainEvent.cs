namespace Booking.Domain.Events;

public interface IDomainEvent
{
    #region Properties

    Guid Id { get; }
    DateTime OccurredOn { get; }

    #endregion
}
