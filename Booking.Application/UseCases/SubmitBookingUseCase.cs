using Booking.Application.DTOs;
using Booking.Domain.Events;
using Booking.Domain.Repositories;
using Booking.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Booking.Application.UseCases;

public class SubmitBookingUseCase
{
    #region Filed

    private readonly IBookingRepository _bookingRepository;
    private readonly IDomainEventPublisher _domainEventPublisher;
    private readonly IBlockedDatesService _blockedDatesService;
    private readonly ILogger<SubmitBookingUseCase> _logger;

    #endregion

    #region Ctor

    public SubmitBookingUseCase(
        IBookingRepository bookingRepository, 
        IDomainEventPublisher domainEventPublisher,
        IBlockedDatesService blockedDatesService,
        ILogger<SubmitBookingUseCase> logger)
    {
        _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
        _domainEventPublisher = domainEventPublisher ?? throw new ArgumentNullException(nameof(domainEventPublisher));
        _blockedDatesService = blockedDatesService ?? throw new ArgumentNullException(nameof(blockedDatesService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #endregion

    #region Method

    /// <summary>
    /// Executes the booking submission workflow.
    /// </summary>
    /// <param name="request">The booking request containing customer ID, start date, end date, and notes.</param>
    /// <returns>
    /// A <see cref="SubmitBookingResponse"/> containing the booking ID, status, and creation timestamp.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the request includes blocked dates or overlaps with an existing booking.
    /// </exception>
    /// <remarks>
    /// The workflow includes:
    /// <list type="number">
    ///   <item>Checking for blocked dates.</item>
    ///   <item>Checking for overlapping bookings.</item>
    ///   <item>Creating and saving the booking.</item>
    ///   <item>Publishing a <see cref="BookingCreatedEvent"/> domain event.</item>
    ///   <item>Returning a response with booking details.</item>
    /// </list>
    /// </remarks>
    public async Task<SubmitBookingResponse> ExecuteAsync(SubmitBookingRequest request)
    {
        _logger.LogInformation("Processing booking request for customer {CustomerId} from {StartDate} to {EndDate}", 
            request.CustomerId, request.StartDate, request.EndDate);

        // Check for blocked dates
        if (await _blockedDatesService.HasBlockedDatesInRangeAsync(request.StartDate, request.EndDate))
        {
            _logger.LogWarning("Booking request contains blocked dates for customer {CustomerId}", request.CustomerId);
            throw new InvalidOperationException("Selected dates include unavailable/blocked days.");
        }

        // Check for overlapping bookings
        var overlappingBookings = await _bookingRepository.GetOverlappingBookingsAsync(
            request.CustomerId, request.StartDate, request.EndDate);

        if (overlappingBookings.Any())
        {
            _logger.LogWarning("Overlapping booking found for customer {CustomerId}", request.CustomerId);
            throw new InvalidOperationException("Customer already has a booking that overlaps with the requested dates.");
        }

        // Create new booking
        var booking = new Domain.Entities.Booking(
            request.CustomerId,
            request.StartDate,
            request.EndDate,
            request.Notes);

        var savedBooking = await _bookingRepository.AddAsync(booking);

        // Publish domain event
        var bookingCreatedEvent = new BookingCreatedEvent(
            savedBooking.BookingId,
            savedBooking.CustomerId,
            savedBooking.StartDate,
            savedBooking.EndDate,
            savedBooking.Notes);
        
        await _domainEventPublisher.PublishAsync(bookingCreatedEvent);

        _logger.LogInformation("Booking {BookingId} created successfully for customer {CustomerId}", 
            savedBooking.BookingId, savedBooking.CustomerId);

        return new SubmitBookingResponse
        {
            BookingId = savedBooking.BookingId,
            Status = "Created",
            CreatedAt = savedBooking.CreatedAt
        };
    }

    #endregion
}
