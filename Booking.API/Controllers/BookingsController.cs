using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using Booking.Application.DTOs;
using Booking.Application.UseCases;

namespace Booking.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    #region Filed  

    private readonly SubmitBookingUseCase _submitBookingUseCase;
    private readonly IValidator<SubmitBookingRequest> _validator;
    private readonly ILogger<BookingsController> _logger;

    #endregion

    #region Ctor

    public BookingsController(
        SubmitBookingUseCase submitBookingUseCase, 
        IValidator<SubmitBookingRequest> validator,
        ILogger<BookingsController> logger)
    {
        _submitBookingUseCase = submitBookingUseCase ?? throw new ArgumentNullException(nameof(submitBookingUseCase));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    #endregion

    #region Method

    /// <summary>
    /// Submit a new booking request
    /// </summary>
    /// <param name="request">The booking request details</param>
    /// <returns>The booking response with ID, status and creation date</returns>
    [HttpPost]
    public async Task<ActionResult<SubmitBookingResponse>> SubmitBooking([FromBody] SubmitBookingRequest request)
    {
        _logger.LogInformation("Received booking submission request for customer {CustomerId}", request?.CustomerId);

        // Validate the request
        var validationResult = await _validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Booking request validation failed: {Errors}", 
                string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
            throw new ValidationException(validationResult.Errors);
        }

        // Process the booking
        var response = await _submitBookingUseCase.ExecuteAsync(request);

        _logger.LogInformation("Booking submission completed successfully with ID {BookingId}", response.BookingId);

        return StatusCode(201, response);
    }

    #endregion
}
