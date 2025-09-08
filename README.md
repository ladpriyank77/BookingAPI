# Booking API

A clean architecture .NET 9 booking API implementing Domain-Driven Design (DDD) principles.

## Architecture

This solution follows Clean Architecture and DDD patterns with the following project structure:

```
BookingAPI/
├── Booking.Domain/          # Core business entities and interfaces
├── Booking.Application/     # Use cases and DTOs
├── Booking.Infrastructure/  # Data access and external services
├── Booking.API/            # Web API controllers and configuration
└── Booking.Tests/          # Unit and integration tests
```

### Booking.Domain
- **Booking Entity**: Contains business rules and validation
- **IBookingRepository**: Repository interface for data access
- **BookingStatus Enum**: Pending, Confirmed, Cancelled

**Business Rules:**
- StartDate must be before EndDate
- StartDate cannot be in the past
- No overlapping bookings for the same customer

### Booking.Application
- **SubmitBookingUseCase**: Core business logic for booking submission
- **DTOs**: SubmitBookingRequest and SubmitBookingResponse
- Handles business rule validation and coordination

### Booking.Infrastructure
- **BookingDbContext**: Entity Framework Core context
- **BookingRepository**: EF Core implementation of IBookingRepository
- Uses SQL Server LocalDB for persistence
- Entity Framework migrations for database schema management

### Booking.API
- **BookingsController**: REST API endpoints
- **FluentValidation**: Input validation
- **Error Handling Middleware**: Centralized error handling
- **Swagger**: API documentation

## API Endpoints

### POST /api/bookings
Submit a new booking request.

**Request Body:**
```json
{
  "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "startDate": "2025-09-10T00:00:00.000Z",
  "endDate": "2025-09-12T00:00:00.000Z",
  "notes": "Conference room booking"
}
```

**Success Response (201):**
```json
{
  "bookingId": "d2c4e6f8-1234-5678-9abc-def123456789",
  "status": "Created",
  "createdAt": "2025-09-07T17:30:00.000Z"
}
```

**Error Response (400):**
```json
{
  "error": "EndDate must be after StartDate"
}
```

## Getting Started

### Prerequisites
- .NET 9 SDK
- Visual Studio 2022 or VS Code (optional)

### Build and Run

1. **Clone/Navigate to the project directory:**
   ```bash
   cd BookingAPI
   ```

2. **Restore packages:**
   ```bash
   dotnet restore
   ```

3. **Build the solution:**
   ```bash
   dotnet build
   ```

4. **Set up the database:**
   ```bash
   # The database migration has already been applied during setup
   # If you need to reset the database:
   dotnet ef database drop --project Booking.Infrastructure --startup-project Booking.API
   dotnet ef database update --project Booking.Infrastructure --startup-project Booking.API
   ```

5. **Run the API:**
   ```bash
   dotnet run --project Booking.API
   ```

6. **Access Swagger UI:**
   Open your browser and go to: `https://localhost:7000` (or the port shown in console)

### Docker Support

1. **Build Docker image:**
   ```bash
   docker build -t booking-api .
   ```

2. **Run with Docker:**
   ```bash
   docker run -p 8080:8080 booking-api
   ```

3. **Access the API:**
   Open your browser and go to: `http://localhost:8080`

### Running Tests

```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --verbosity normal

# Run only unit tests
dotnet test --filter "FullyQualifiedName~Unit"

# Run only integration tests
dotnet test --filter "FullyQualifiedName~Integration"
```

## Sample cURL Requests

### Valid Booking Request
```bash
curl -X POST "https://localhost:7000/api/bookings" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "startDate": "2025-09-10T10:00:00.000Z",
    "endDate": "2025-09-10T14:00:00.000Z",
    "notes": "Meeting room reservation"
  }'
```

### Invalid Request (EndDate before StartDate)
```bash
curl -X POST "https://localhost:7000/api/bookings" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "startDate": "2025-09-10T14:00:00.000Z",
    "endDate": "2025-09-10T10:00:00.000Z",
    "notes": "Invalid booking"
  }'
```

### Overlapping Booking Test
```bash
# First booking
curl -X POST "https://localhost:7000/api/bookings" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "startDate": "2025-09-15T10:00:00.000Z",
    "endDate": "2025-09-15T14:00:00.000Z",
    "notes": "First booking"
  }'

# Second overlapping booking (will fail)
curl -X POST "https://localhost:7000/api/bookings" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "startDate": "2025-09-15T12:00:00.000Z",
    "endDate": "2025-09-15T16:00:00.000Z",
    "notes": "Overlapping booking"
  }'
```

## Features

- ✅ Clean Architecture with DDD
- ✅ Entity validation and business rules
- ✅ Repository pattern with EF Core
- ✅ FluentValidation for input validation
- ✅ Centralized error handling
- ✅ Swagger/OpenAPI documentation
- ✅ Structured logging with ILogger
- ✅ Unit tests with Moq
- ✅ Integration tests with WebApplicationFactory
- ✅ SQL Server LocalDB for data persistence
- ✅ Entity Framework migrations for database schema management
- ✅ Domain events (BookingCreated) with in-memory publisher
- ✅ Docker containerization support
- ✅ Advanced business rules (6-month advance window, duration limits)

## Project Structure Details

```
BookingAPI/
├── Booking.Domain/
│   ├── Entities/
│   │   └── Booking.cs                 # Core entity with business rules
│   └── Repositories/
│       └── IBookingRepository.cs      # Repository contract
├── Booking.Application/
│   ├── DTOs/
│   │   ├── SubmitBookingRequest.cs    # Input DTO
│   │   └── SubmitBookingResponse.cs   # Response DTO
│   └── UseCases/
│       └── SubmitBookingUseCase.cs    # Business logic
├── Booking.Infrastructure/
│   ├── Data/
│   │   └── BookingDbContext.cs        # EF Core context
│   └── Repositories/
│       └── BookingRepository.cs       # EF Core repository
├── Booking.API/
│   ├── Controllers/
│   │   └── BookingsController.cs      # REST API controller
│   ├── Middleware/
│   │   └── ErrorHandlingMiddleware.cs # Error handling
│   ├── Validators/
│   │   └── SubmitBookingRequestValidator.cs # FluentValidation
│   └── Program.cs                     # Application configuration
└── Booking.Tests/
    ├── Unit/
    │   └── SubmitBookingUseCaseTests.cs # Unit tests
    └── Integration/
        └── BookingsControllerIntegrationTests.cs # API tests
```

## Dependencies

### Main Projects
- **Microsoft.EntityFrameworkCore.InMemory** - In-memory database
- **FluentValidation.AspNetCore** - Input validation
- **Swashbuckle.AspNetCore** - Swagger/OpenAPI
- **Microsoft.Extensions.Logging.Abstractions** - Logging

### Test Project
- **xUnit** - Testing framework
- **Moq** - Mocking framework
- **Microsoft.AspNetCore.Mvc.Testing** - Integration testing

## Development Notes

- The API uses SQL Server LocalDB for data persistence
- Database: `BookingAPI` on `(localdb)\MSSQLLocalDB`
- All dates are handled in UTC
- BookingStatus: 0=Pending, 1=Confirmed, 2=Cancelled
- The application includes comprehensive logging for debugging and monitoring
- Error responses follow a consistent `{"error": "message"}` format
- Database migrations are managed through Entity Framework Core

## Next Steps

For production deployment, consider:
- Replace in-memory database with persistent storage (SQL Server, PostgreSQL)
- Add authentication and authorization
- Implement additional endpoints (GET, PUT, DELETE)
- Add caching for better performance
- Implement health checks
- Add containerization with Docker
- Set up CI/CD pipeline
