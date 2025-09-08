namespace Booking.Application.DTOs;

public class SubmitBookingRequest
{
    #region Properties 

    public Guid CustomerId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Notes { get; set; } = string.Empty;

    #endregion
}
