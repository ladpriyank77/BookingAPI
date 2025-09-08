using Booking.Domain.Services;

namespace Booking.Infrastructure.Services;

public class BlockedDatesService : IBlockedDatesService
{
    #region Method

    // In a real implementation, this would come from a database or external service
    private static readonly List<DateTime> BlockedDates = new()
    {
        new DateTime(2025, 12, 25), // Christmas Day
        new DateTime(2025, 1, 1),   // New Year's Day
        new DateTime(2025, 7, 4),   // Independence Day
        // Add more blocked dates as needed
    };

    /// <summary>
    /// Retrieves the list of blocked dates.
    /// </summary>
    /// <returns>A collection of blocked dates.</returns>
    public Task<IEnumerable<DateTime>> GetBlockedDatesAsync()
    {
        return Task.FromResult(BlockedDates.AsEnumerable());
    }

    /// </summary>
    /// <param name="startDate">The start date of the range (inclusive).</param>
    /// <param name="endDate">The end date of the range (exclusive).</param>
    /// <returns><c>true</c> if the range contains blocked dates; otherwise, <c>false</c>.</returns>
    public Task<bool> HasBlockedDatesInRangeAsync(DateTime startDate, DateTime endDate)
    {
        var hasBlockedDates = BlockedDates.Any(blockedDate => 
            blockedDate >= startDate.Date && blockedDate < endDate.Date);
        
        return Task.FromResult(hasBlockedDates);
    }

    #endregion
}
