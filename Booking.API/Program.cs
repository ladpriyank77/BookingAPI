using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Booking.Application.DTOs;
using Booking.Application.UseCases;
using Booking.Domain.Repositories;
using Booking.Infrastructure.Data;
using Booking.Infrastructure.Repositories;
using Booking.Infrastructure.Events;
using Booking.Infrastructure.Services;
using Booking.Domain.Events;
using Booking.Domain.Services;
using Booking.API.Validators;
using Booking.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Entity Framework with SQL Server LocalDB
builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add repositories
builder.Services.AddScoped<IBookingRepository, BookingRepository>();

// Add domain event publisher
builder.Services.AddScoped<IDomainEventPublisher, InMemoryDomainEventPublisher>();

// Add domain services
builder.Services.AddScoped<IBlockedDatesService, BlockedDatesService>();

// Add use cases
builder.Services.AddScoped<SubmitBookingUseCase>();

// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<SubmitBookingRequestValidator>();

// Add Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo 
    { 
        Title = "Booking API", 
        Version = "v1",
        Description = "A clean architecture booking API with DDD principles"
    });
    
    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Add logging
builder.Services.AddLogging();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Booking API V1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at the app's root
    });
}

// Add custom error handling middleware
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Make Program accessible for integration tests
public partial class Program { }
