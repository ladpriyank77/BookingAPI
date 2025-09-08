namespace Booking.Domain.Entities;

public class Booking
{
    #region Properties

    public Guid BookingId { get; private set; }
    public Guid CustomerId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public BookingStatus Status { get; private set; }

    #endregion

    #region Ctor

    // Private constructor for EF Core
    private Booking() { }

    public Booking(Guid customerId, DateTime startDate, DateTime endDate, string notes)
    {
        ValidateBookingRules(startDate, endDate);
        
        BookingId = Guid.NewGuid();
        CustomerId = customerId;
        StartDate = startDate;
        EndDate = endDate;
        Notes = notes ?? string.Empty;
        CreatedAt = DateTime.UtcNow;
        Status = BookingStatus.Pending;
    }

    #endregion

    #region Method

    public void Confirm()
    {
        Status = BookingStatus.Confirmed;
    }

    public void Cancel()
    {
        Status = BookingStatus.Cancelled;
    }

    private static void ValidateBookingRules(DateTime startDate, DateTime endDate)
    {
        if (startDate >= endDate)
        {
            throw new ArgumentException("StartDate must be before EndDate");
        }

        if (startDate < DateTime.Today)
        {
            throw new ArgumentException("StartDate cannot be in the past");
        }

        // Lead-time notice: require at least 24 hours advance notice
        if (startDate < DateTime.UtcNow.AddHours(24))
        {
            throw new ArgumentException("Bookings must be made at least 24 hours in advance");
        }

        // Maximum advance window: cannot book more than 6 months out
        var sixMonthsFromNow = DateTime.UtcNow.AddMonths(6);
        if (endDate > sixMonthsFromNow)
        {
            throw new ArgumentException("Bookings cannot extend beyond 6 months from today");
        }

        // Duration limits: between 1 and 30 days
        var duration = (endDate - startDate).TotalDays;
        if (duration < 1)
        {
            throw new ArgumentException("Booking duration must be at least 1 day");
        }
        if (duration > 30)
        {
            throw new ArgumentException("Booking duration cannot exceed 30 days");
        }
    }

    public bool OverlapsWith(Booking other)
    {
        return StartDate < other.EndDate && EndDate > other.StartDate;
    }

    #endregion
}

/// <summary>
/// Enumeration representing the different statuses of a booking.
/// </summary>
public enum BookingStatus
{
    /// <summary>
    /// Booking is pending confirmation.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Booking has been confirmed.
    /// </summary>
    Confirmed = 1,

    /// <summary>
    /// Booking has been cancelled.
    /// </summary>
    Cancelled = 2
}
