using Booking.Domain.Repositories;
using Booking.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Booking.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    #region Filed 

    private readonly BookingDbContext _context;

    #endregion

    #region Ctor

    public BookingRepository(BookingDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    #endregion

    #region Method

    /// <summary>
    /// Retrieves a booking by its unique booking ID.
    /// </summary>
    /// <param name="bookingId">The unique identifier of the booking.</param>
    /// <returns>The booking entity if found; otherwise, null.</returns>
    public async Task<Domain.Entities.Booking> GetByIdAsync(Guid bookingId)
    {
        return await _context.Bookings
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);
    }

    /// <summary>
    /// Retrieves all bookings for a specific customer.
    /// </summary>
    /// <param name="customerId">The unique identifier of the customer.</param>
    /// <returns>A collection of bookings for the specified customer.</returns>
    public async Task<IEnumerable<Domain.Entities.Booking>> GetByCustomerIdAsync(Guid customerId)
    {
        return await _context.Bookings
            .Where(b => b.CustomerId == customerId)
            .OrderBy(b => b.StartDate)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves all bookings for a customer that overlap with a given date range.
    /// </summary>
    /// <param name="customerId">The unique identifier of the customer.</param>
    /// <param name="startDate">The start date of the range.</param>
    /// <param name="endDate">The end date of the range.</param>
    /// <returns>A collection of overlapping bookings.</returns>
    public async Task<IEnumerable<Domain.Entities.Booking>> GetOverlappingBookingsAsync(Guid customerId, DateTime startDate, DateTime endDate)
    {
        return await _context.Bookings
            .Where(b => b.CustomerId == customerId 
                && b.Status != Domain.Entities.BookingStatus.Cancelled
                && b.StartDate < endDate 
                && b.EndDate > startDate)
            .ToListAsync();
    }

    /// <summary>
    /// Adds a new booking to the database.
    /// </summary>
    /// <param name="booking">The booking entity to add.</param>
    /// <returns>The added booking entity.</returns>
    public async Task<Domain.Entities.Booking> AddAsync(Domain.Entities.Booking booking)
    {
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        return booking;
    }

    #endregion
}
