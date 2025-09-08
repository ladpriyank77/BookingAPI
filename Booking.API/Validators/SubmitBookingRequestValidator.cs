using FluentValidation;
using Booking.Application.DTOs;

namespace Booking.API.Validators;

public class SubmitBookingRequestValidator : AbstractValidator<SubmitBookingRequest>
{
    public SubmitBookingRequestValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("CustomerId is required");

        RuleFor(x => x.StartDate)
            .NotEmpty()
            .WithMessage("StartDate is required")
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("StartDate cannot be in the past")
            .Must(startDate => startDate >= DateTime.UtcNow.AddHours(24))
            .WithMessage("Bookings must be made at least 24 hours in advance");

        RuleFor(x => x.EndDate)
            .NotEmpty()
            .WithMessage("EndDate is required")
            .GreaterThan(x => x.StartDate)
            .WithMessage("EndDate must be after StartDate")
            .Must(endDate => endDate <= DateTime.UtcNow.AddMonths(6))
            .WithMessage("Bookings cannot extend beyond 6 months from today");

        // Duration validation
        RuleFor(x => x)
            .Must(request => (request.EndDate - request.StartDate).TotalDays >= 1)
            .WithMessage("Booking duration must be at least 1 day")
            .Must(request => (request.EndDate - request.StartDate).TotalDays <= 30)
            .WithMessage("Booking duration cannot exceed 30 days");

        RuleFor(x => x.Notes)
            .MaximumLength(1000)
            .WithMessage("Notes cannot exceed 1000 characters");
    }
}
