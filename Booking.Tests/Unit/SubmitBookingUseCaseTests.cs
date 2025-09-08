using Booking.Application.DTOs;
using Booking.Application.UseCases;
using Booking.Domain.Events;
using Booking.Domain.Repositories;
using Booking.Domain.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace Booking.Tests.Unit;

public class SubmitBookingUseCaseTests
{
    #region Filed

    private readonly Mock<IBookingRepository> _mockRepository;
    private readonly Mock<IDomainEventPublisher> _mockEventPublisher;
    private readonly Mock<IBlockedDatesService> _mockBlockedDatesService;
    private readonly Mock<ILogger<SubmitBookingUseCase>> _mockLogger;
    private readonly SubmitBookingUseCase _useCase;

    #endregion

    #region Ctor

    public SubmitBookingUseCaseTests()
    {
        _mockRepository = new Mock<IBookingRepository>();
        _mockEventPublisher = new Mock<IDomainEventPublisher>();
        _mockBlockedDatesService = new Mock<IBlockedDatesService>();
        _mockLogger = new Mock<ILogger<SubmitBookingUseCase>>();
        _useCase = new SubmitBookingUseCase(_mockRepository.Object, _mockEventPublisher.Object, _mockBlockedDatesService.Object, _mockLogger.Object);
    }

    #endregion

    #region Method

    [Fact]
    public async Task ExecuteAsync_ValidRequest_ReturnsBookingResponse()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(2); // 48 hours from now
        var endDate = DateTime.UtcNow.AddDays(4);   // 96 hours from now
        var notes = "Test booking";

        var request = new SubmitBookingRequest
        {
            CustomerId = customerId,
            StartDate = startDate,
            EndDate = endDate,
            Notes = notes
        };

        var expectedBooking = new Domain.Entities.Booking(customerId, startDate, endDate, notes);

        _mockBlockedDatesService.Setup(s => s.HasBlockedDatesInRangeAsync(startDate, endDate))
                              .ReturnsAsync(false);

        _mockRepository.Setup(r => r.GetOverlappingBookingsAsync(customerId, startDate, endDate))
                      .ReturnsAsync(Enumerable.Empty<Domain.Entities.Booking>());

        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Domain.Entities.Booking>()))
                      .ReturnsAsync(expectedBooking);

        _mockEventPublisher.Setup(p => p.PublishAsync(It.IsAny<BookingCreatedEvent>()))
                         .Returns(Task.CompletedTask);

        // Act
        var result = await _useCase.ExecuteAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedBooking.BookingId, result.BookingId);
        Assert.Equal("Created", result.Status);
        Assert.Equal(expectedBooking.CreatedAt, result.CreatedAt);

        _mockRepository.Verify(r => r.GetOverlappingBookingsAsync(customerId, startDate, endDate), Times.Once);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Domain.Entities.Booking>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_OverlappingBookingExists_ThrowsInvalidOperationException()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(2);
        var endDate = DateTime.UtcNow.AddDays(4);

        var request = new SubmitBookingRequest
        {
            CustomerId = customerId,
            StartDate = startDate,
            EndDate = endDate,
            Notes = "Test booking"
        };

        var existingBooking = new Domain.Entities.Booking(
            customerId, 
            DateTime.UtcNow.AddDays(3), 
            DateTime.UtcNow.AddDays(5), 
            "Existing booking");

        _mockBlockedDatesService.Setup(s => s.HasBlockedDatesInRangeAsync(startDate, endDate))
                              .ReturnsAsync(false);

        _mockRepository.Setup(r => r.GetOverlappingBookingsAsync(customerId, startDate, endDate))
                      .ReturnsAsync(new[] { existingBooking });

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync(request));
        Assert.Contains("overlaps", exception.Message);

        _mockRepository.Verify(r => r.GetOverlappingBookingsAsync(customerId, startDate, endDate), Times.Once);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Domain.Entities.Booking>()), Times.Never);
    }

    #endregion
}
