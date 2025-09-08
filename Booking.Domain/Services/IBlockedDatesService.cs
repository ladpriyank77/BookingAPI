namespace Booking.Domain.Services;

public interface IBlockedDatesService
{
    /// <summary>
    /// Retrieves the list of blocked dates.
    /// </summary>
    /// <returns>A collection of blocked dates.</returns>
    Task<IEnumerable<DateTime>> GetBlockedDatesAsync();

    /// </summary>
    /// <param name="startDate">The start date of the range (inclusive).</param>
    /// <param name="endDate">The end date of the range (exclusive).</param>
    /// <returns><c>true</c> if the range contains blocked dates; otherwise, <c>false</c>.</returns>
    Task<bool> HasBlockedDatesInRangeAsync(DateTime startDate, DateTime endDate);
}
