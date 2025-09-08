namespace Booking.Domain.Repositories;

public interface IBookingRepository
{
    /// <summary>
    /// Retrieves a booking by its unique booking ID.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking.</param>
    /// <returns>The booking entity if found; otherwise, null.</returns>
    Task<Entities.Booking> GetByIdAsync(Guid bookingId);

    /// <summary>
    /// Retrieves all bookings for a specific customer.
    /// </summary>
    /// <param name="customerId">The unique identifier of the customer.</param>
    /// <returns>A collection of bookings for the specified customer.</returns>
    Task<IEnumerable<Entities.Booking>> GetByCustomerIdAsync(Guid customerId);

    /// <summary>
    /// Retrieves all bookings for a customer that overlap with a given date range.
    /// </summary>
    /// <param name="customerId">The unique identifier of the customer.</param>
    /// <param name="startDate">The start date of the range.</param>
    /// <param name="endDate">The end date of the range.</param>
    /// <returns>A collection of overlapping bookings.</returns>
    Task<IEnumerable<Entities.Booking>> GetOverlappingBookingsAsync(Guid customerId, DateTime startDate, DateTime endDate);

    /// <summary>
    /// Adds a new booking to the database.
    /// </summary>
    /// <param name="booking">The booking entity to add.</param>
    /// <returns>The added booking entity.</returns>
    Task<Entities.Booking> AddAsync(Entities.Booking booking);
}
