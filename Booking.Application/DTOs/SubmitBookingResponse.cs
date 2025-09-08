namespace Booking.Application.DTOs;

public class SubmitBookingResponse
{
    #region Properties

    public Guid BookingId { get; set; }
    public string Status { get; set; } = "Created";
    public DateTime CreatedAt { get; set; }

    #endregion
}
