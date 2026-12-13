using Microsoft.Extensions.Logging;
using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Enums;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Time;
using RoyalTreatment.Services.Booking;
using RoyalTreatment.Services.Common;

namespace RoyalTreatment.Services.Appointments;

/// <summary>Admin appointment management. Uses the same availability rules as customers, minus notice limits.</summary>
public sealed class AppointmentService(
    ICatalogService catalog,
    IAvailabilityService availability,
    IAppointmentRepository appointments,
    IClock clock,
    StudioTime studio,
    ILogger<AppointmentService> logger) : IAppointmentService
{
    private const int MaxRangeDays = 62;

    public async Task<IReadOnlyList<AdminAppointmentDto>> ListAsync(string? from, string? to, bool includeCancelled, CancellationToken ct = default)
    {
        var today = studio.Today(clock.UtcNow);
        var start = StudioTime.TryParseDate(from, out var f) ? f : today;
        var end = StudioTime.TryParseDate(to, out var t) ? t : start.AddDays(6);
        if (end < start) throw BookingException.Validation("to", "The end date must be after the start date.");
        if (end.DayNumber - start.DayNumber + 1 > MaxRangeDays)
            throw BookingException.Validation("to", $"Ask for at most {MaxRangeDays} days at a time.");

        var list = await appointments.GetForRangeAsync(
            studio.StartOfDayUtc(start), studio.StartOfDayUtc(end.AddDays(1)), includeCancelled, ct);

        return list.OrderBy(a => a.StartsAt).Select(a => AppointmentMapper.ToAdminDto(a, studio)).ToList();
    }

    public async Task<AdminAppointmentDto> GetAsync(Guid id, CancellationToken ct = default) =>
        AppointmentMapper.ToAdminDto(await FindAsync(id, ct), studio);

    public async Task<AdminAppointmentDto> CreateAsync(AdminAppointmentRequest request, CancellationToken ct = default)
    {
        var (input, notes) = ValidateInput(request);
        var selection = await catalog.ResolveAsync(request.ServiceId, request.AddOnIds, ct);

        await availability.EnsureBookableAsync(new SlotRequest(
            input.Date, input.StartTime, selection.TotalMinutes,
            IgnoreAppointmentId: null, EnforceCustomerRules: false, AllowOutsideHours: request.AllowOutsideHours), ct);

        var now = clock.UtcNow;
        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            ConfirmationCode = await NewUniqueCodeAsync(ct),
            ManageToken = Codes.NewManageToken(),
            FirstName = input.FirstName,
            LastName = input.LastName,
            Phone = input.Phone,
            Notes = notes,
            Status = AppointmentStatus.Booked,
            Source = AppointmentSource.Admin,
            CreatedAt = now,
            UpdatedAt = now,
        };
        AppointmentMapper.ApplySelection(appointment, selection, studio.ToUtc(input.Date, input.StartTime));

        try
        {
            await appointments.AddAsync(appointment, ct);
        }
        catch (SlotConflictException)
        {
            throw BookingException.SlotUnavailable();
        }

        logger.LogInformation("Admin created {Code}", appointment.ConfirmationCode);
        return AppointmentMapper.ToAdminDto(appointment, studio);
    }

    public async Task<AdminAppointmentDto> UpdateAsync(Guid id, AdminAppointmentRequest request, CancellationToken ct = default)
    {
        var appointment = await FindAsync(id, ct);
        if (appointment.Status == AppointmentStatus.Cancelled)
            throw BookingException.Rule(ErrorCodes.AlreadyCancelled, "This appointment was cancelled and can't be edited. Add a new one instead.");

        var (input, notes) = ValidateInput(request);
        var selection = await catalog.ResolveAsync(request.ServiceId, request.AddOnIds, ct);

        await availability.EnsureBookableAsync(new SlotRequest(
            input.Date, input.StartTime, selection.TotalMinutes,
            IgnoreAppointmentId: appointment.Id, EnforceCustomerRules: false, AllowOutsideHours: request.AllowOutsideHours), ct);

        appointment.FirstName = input.FirstName;
        appointment.LastName = input.LastName;
        appointment.Phone = input.Phone;
        appointment.Notes = notes;
        appointment.UpdatedAt = clock.UtcNow;
        AppointmentMapper.ApplySelection(appointment, selection, studio.ToUtc(input.Date, input.StartTime));

        try
        {
            await appointments.UpdateAsync(appointment, ct);
        }
        catch (SlotConflictException)
        {
            throw BookingException.SlotUnavailable();
        }

        logger.LogInformation("Admin updated {Code}", appointment.ConfirmationCode);
        return AppointmentMapper.ToAdminDto(appointment, studio);
    }

    /// <summary>Soft delete: marks the appointment Cancelled so history is kept and the slot frees up.</summary>
    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var appointment = await FindAsync(id, ct);
        if (appointment.Status == AppointmentStatus.Cancelled) return;

        var now = clock.UtcNow;
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancelledAt = now;
        appointment.UpdatedAt = now;
        await appointments.UpdateAsync(appointment, ct);
        logger.LogInformation("Admin cancelled {Code}", appointment.ConfirmationCode);
    }

    private static (AppointmentInput Input, string? Notes) ValidateInput(AdminAppointmentRequest request)
    {
        var errors = new Dictionary<string, string>();
        var notes = InputValidator.CleanNotes(request.Notes, errors);
        var input = InputValidator.Validate(request.FirstName, request.LastName, request.Phone, request.Date, request.StartTime, errors);
        return (input, notes);
    }

    private async Task<Appointment> FindAsync(Guid id, CancellationToken ct) =>
        await appointments.GetByIdAsync(id, ct) ?? throw BookingException.NotFound("That appointment wasn't found.");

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
