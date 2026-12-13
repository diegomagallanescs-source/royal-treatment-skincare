using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Enums;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Options;
using RoyalTreatment.Core.Time;
using RoyalTreatment.Services.Common;

namespace RoyalTreatment.Services.Booking;

/// <summary>Public booking flow: book, look up, cancel, calendar file.</summary>
public sealed class BookingService(
    ICatalogService catalog,
    IAvailabilityService availability,
    IAppointmentRepository appointments,
    IClock clock,
    StudioTime studio,
    IOptions<BookingOptions> bookingOptions,
    IOptions<StudioOptions> studioOptions,
    ILogger<BookingService> logger) : IBookingService
{
    private const int MaxIdempotencyKeyLength = 100;
    private BookingOptions Rules => bookingOptions.Value;

    public async Task<BookingDto> CreateAsync(CreateBookingRequest request, string? idempotencyKey, CancellationToken ct = default)
    {
        // Bots fill every field; people never see this one
        if (!string.IsNullOrEmpty(request.Website))
        {
            logger.LogWarning("Booking rejected by honeypot");
            throw BookingException.Validation("form", "We couldn't process this request.");
        }

        idempotencyKey = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();
        if (idempotencyKey?.Length > MaxIdempotencyKeyLength) idempotencyKey = null;

        // Same request sent twice (double-tap, retry after a timeout): return the first booking
        if (idempotencyKey is not null && await appointments.GetByIdempotencyKeyAsync(idempotencyKey, ct) is { } existing)
            return ToDto(existing);

        var input = InputValidator.Validate(request.FirstName, request.LastName, request.Phone, request.Date, request.StartTime);
        var selection = await catalog.ResolveAsync(request.ServiceId, request.AddOnIds, ct);

        // Re-checks hours, notice, and overlaps against live data — a stale page can't slip through
        await availability.EnsureBookableAsync(new SlotRequest(
            input.Date, input.StartTime, selection.TotalMinutes,
            IgnoreAppointmentId: null, EnforceCustomerRules: true, AllowOutsideHours: false), ct);

        var now = clock.UtcNow;
        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            ConfirmationCode = await NewUniqueCodeAsync(ct),
            ManageToken = Codes.NewManageToken(),
            FirstName = input.FirstName,
            LastName = input.LastName,
            Phone = input.Phone,
            Status = AppointmentStatus.Booked,
            Source = AppointmentSource.Online,
            IdempotencyKey = idempotencyKey,
            CreatedAt = now,
            UpdatedAt = now,
        };
        AppointmentMapper.ApplySelection(appointment, selection, studio.ToUtc(input.Date, input.StartTime));

        try
        {
            // The database exclusion constraint is the final guard against two
            // people submitting the same slot at the same instant.
            await appointments.AddAsync(appointment, ct);
        }
        catch (SlotConflictException)
        {
            throw BookingException.SlotUnavailable();
        }
        catch (DuplicateKeyException) when (idempotencyKey is not null)
        {
            var first = await appointments.GetByIdempotencyKeyAsync(idempotencyKey, ct);
            if (first is not null) return ToDto(first);
            throw;
        }

        logger.LogInformation("Booked {Code} for {Start:u} ({Minutes} min)", appointment.ConfirmationCode, appointment.StartsAt, appointment.TotalMinutes);
        return ToDto(appointment);
    }

    public async Task<BookingDto> GetAsync(string manageToken, CancellationToken ct = default) =>
        ToDto(await FindAsync(manageToken, ct));

    public async Task<BookingDto> CancelAsync(string manageToken, CancellationToken ct = default)
    {
        var appointment = await FindAsync(manageToken, ct);

        // Cancelling twice is harmless: just show the cancelled booking
        if (appointment.Status == AppointmentStatus.Cancelled) return ToDto(appointment);

        if (!CanCancel(appointment))
            throw BookingException.Rule(ErrorCodes.CancelTooLate,
                $"Online cancellation closes {Rules.CancelCutoffHours} hours before your appointment. " +
                $"Please call {studioOptions.Value.Phone} and we'll help you.");

        var now = clock.UtcNow;
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancelledAt = now;
        appointment.UpdatedAt = now;
        await appointments.UpdateAsync(appointment, ct);

        logger.LogInformation("Customer cancelled {Code}", appointment.ConfirmationCode);
        return ToDto(appointment);
    }

    public async Task<string> GetCalendarFileAsync(string manageToken, CancellationToken ct = default)
    {
        var appointment = await FindAsync(manageToken, ct);
        return CalendarFile.Build(appointment, studioOptions.Value, clock.UtcNow);
    }

    private async Task<Appointment> FindAsync(string manageToken, CancellationToken ct)
    {
        // Reject malformed tokens before touching the database
        if (!Codes.LooksLikeToken(manageToken) || await appointments.GetByManageTokenAsync(manageToken, ct) is not { } appointment)
            throw BookingException.NotFound("We couldn't find that booking. Please check your link or call us.");
        return appointment;
    }

    private bool CanCancel(Appointment a) =>
        a.Status == AppointmentStatus.Booked && a.StartsAt - clock.UtcNow >= TimeSpan.FromHours(Rules.CancelCutoffHours);

    private BookingDto ToDto(Appointment a) => AppointmentMapper.ToBookingDto(
        a, studio, CanCancel(a),
        $"You can cancel online up to {Rules.CancelCutoffHours} hours before your appointment. After that, please call {studioOptions.Value.Phone}.");

    private async Task<string> NewUniqueCodeAsync(CancellationToken ct)
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var code = Codes.NewConfirmationCode();
            if (!await appointments.ConfirmationCodeExistsAsync(code, ct)) return code;
        }
        throw new InvalidOperationException("Could not generate a unique confirmation code.");
    }
}
