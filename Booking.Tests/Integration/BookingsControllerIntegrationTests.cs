using Booking.Application.DTOs;
using Booking.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Booking.Tests.Integration;

public class BookingsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    #region Filed 

    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;

    #endregion

    #region Ctor

    public BookingsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "InMemory"
                });
            });
            
            builder.ConfigureServices((hostContext, services) =>
            {
                // Remove existing DbContext
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<BookingDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory database
                services.AddDbContext<BookingDbContext>(options =>
                {
                    options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}");
                });

                // Ensure database is created
                var serviceProvider = services.BuildServiceProvider();
                using var scope = serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
                dbContext.Database.EnsureCreated();
            });
        });
        _client = _factory.CreateClient();
    }

    #endregion

    #region Method

    [Fact]
    public async Task PostBooking_ValidRequest_ReturnsCreatedResponse()
    {
        // Arrange
        var request = new SubmitBookingRequest
        {
            CustomerId = Guid.NewGuid(),
            StartDate = DateTime.UtcNow.AddDays(2), // 48 hours from now to meet 24-hour requirement
            EndDate = DateTime.UtcNow.AddDays(4),   // 96 hours from now
            Notes = "Integration test booking"
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/bookings", content);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var bookingResponse = JsonSerializer.Deserialize<SubmitBookingResponse>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(bookingResponse);
        Assert.NotEqual(Guid.Empty, bookingResponse.BookingId);
        Assert.Equal("Created", bookingResponse.Status);
        Assert.True(bookingResponse.CreatedAt <= DateTime.UtcNow);
    }

    [Fact]
    public async Task PostBooking_InvalidRequest_ReturnsBadRequest()
    {
        // Arrange - Invalid request with end date before start date
        var request = new SubmitBookingRequest
        {
            CustomerId = Guid.NewGuid(),
            StartDate = DateTime.Today.AddDays(3),
            EndDate = DateTime.Today.AddDays(1), // End before start
            Notes = "Invalid booking"
        };

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/bookings", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.Contains("error", responseContent);
    }

    [Fact]
    public async Task PostBooking_OverlappingBooking_ReturnsBadRequest()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var startDate = DateTime.UtcNow.AddDays(10); // 10 days from now
        var endDate = DateTime.UtcNow.AddDays(12);   // 12 days from now

        // First booking
        var firstRequest = new SubmitBookingRequest
        {
            CustomerId = customerId,
            StartDate = startDate,
            EndDate = endDate,
            Notes = "First booking"
        };

        var firstJson = JsonSerializer.Serialize(firstRequest);
        var firstContent = new StringContent(firstJson, Encoding.UTF8, "application/json");

        // Second overlapping booking
        var secondRequest = new SubmitBookingRequest
        {
            CustomerId = customerId,
            StartDate = startDate.AddDays(1), // Overlapping dates
            EndDate = endDate.AddDays(1),
            Notes = "Overlapping booking"
        };

        var secondJson = JsonSerializer.Serialize(secondRequest);
        var secondContent = new StringContent(secondJson, Encoding.UTF8, "application/json");

        // Act
        var firstResponse = await _client.PostAsync("/api/bookings", firstContent);
        var secondResponse = await _client.PostAsync("/api/bookings", secondContent);

        // Assert
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, secondResponse.StatusCode);

        var secondResponseContent = await secondResponse.Content.ReadAsStringAsync();
        Assert.Contains("overlaps", secondResponseContent);
    }

    #endregion
}
