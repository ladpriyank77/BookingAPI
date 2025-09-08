namespace Booking.Domain.Events;

public class BookingCreatedEvent : IDomainEvent
{
    #region Properties

    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
    
    public Guid BookingId { get; }
    public Guid CustomerId { get; }
    public DateTime StartDate { get; }
    public DateTime EndDate { get; }
    public string Notes { get; }

    #endregion

    #region Ctor

    public BookingCreatedEvent(Guid bookingId, Guid customerId, DateTime startDate, DateTime endDate, string notes)
    {
        BookingId = bookingId;
        CustomerId = customerId;
        StartDate = startDate;
        EndDate = endDate;
        Notes = notes;
    }

    #endregion
}
