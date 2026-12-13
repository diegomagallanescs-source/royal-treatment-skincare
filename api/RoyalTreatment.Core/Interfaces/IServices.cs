using RoyalTreatment.Core.Contracts;

namespace RoyalTreatment.Core.Interfaces;

public interface ICatalogService
{
    Task<CatalogResponse> GetCatalogAsync(CancellationToken ct = default);

    /// <summary>
    /// Validates a treatment + add-ons choice against the database and totals it.
    /// Throws a validation/rule BookingException for unknown, inactive or mismatched services.
    /// </summary>
    Task<ServiceSelection> ResolveAsync(int serviceId, IReadOnlyCollection<int>? addOnIds, CancellationToken ct = default);
}

public interface IScheduleService
{
    Task<ScheduleDto> GetScheduleAsync(CancellationToken ct = default);
    Task<ScheduleDto> SaveWeeklyAsync(SaveWeeklyHoursRequest request, CancellationToken ct = default);
    Task<ScheduleDto> AddOverrideAsync(AddOverrideRequest request, CancellationToken ct = default);
    Task<ScheduleDto> RemoveOverrideAsync(string date, CancellationToken ct = default);

    /// <summary>Removes every special date in [from, to] (to defaults to from).</summary>
    Task<ScheduleDto> RemoveOverridesAsync(string from, string? to, CancellationToken ct = default);

    /// <summary>Opening hours for each date in [from, to], overrides applied.</summary>
    Task<IReadOnlyDictionary<DateOnly, DayHours>> GetHoursAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
}

public interface IAvailabilityService
{
    Task<AvailabilityResponse> GetAvailabilityAsync(
        int serviceId, IReadOnlyCollection<int>? addOnIds, string? from, string? to, CancellationToken ct = default);

    /// <summary>
    /// Throws a BookingException if the slot can't be booked right now.
    /// Re-reads hours and appointments, so a stale page can never slip through.
    /// </summary>
    Task EnsureBookableAsync(SlotRequest slot, CancellationToken ct = default);
}

public interface IBookingService
{
    Task<BookingDto> CreateAsync(CreateBookingRequest request, string? idempotencyKey, CancellationToken ct = default);
    Task<BookingDto> GetAsync(string manageToken, CancellationToken ct = default);
    Task<BookingDto> CancelAsync(string manageToken, CancellationToken ct = default);
    Task<string> GetCalendarFileAsync(string manageToken, CancellationToken ct = default);
}

public interface IAppointmentService
{
    Task<IReadOnlyList<AdminAppointmentDto>> ListAsync(string? from, string? to, bool includeCancelled, CancellationToken ct = default);
    Task<AdminAppointmentDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<AdminAppointmentDto> CreateAsync(AdminAppointmentRequest request, CancellationToken ct = default);
    Task<AdminAppointmentDto> UpdateAsync(Guid id, AdminAppointmentRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public interface IClock
{
    DateTime UtcNow { get; }
}

/// <summary>A validated treatment + add-ons choice with totals.</summary>
public sealed record ServiceSelection(
    IReadOnlyList<SelectedService> Items,
    int TotalMinutes,
    int TotalPriceCents,
    bool TotalPriceFrom)
{
    public SelectedService Main => Items[0];
}

public sealed record SelectedService(int Id, string Name, int DurationMinutes, int PriceCents, bool PriceFrom, bool IsAddOn);

/// <summary>Open hours for one date. Closed when IsOpen is false.</summary>
public sealed record DayHours(bool IsOpen, TimeOnly Open, TimeOnly Close, string? Note);

/// <summary>A candidate booking time to check.</summary>
public sealed record SlotRequest(
    DateOnly Date,
    TimeOnly StartTime,
    int DurationMinutes,
    Guid? IgnoreAppointmentId,
    bool EnforceCustomerRules,
    bool AllowOutsideHours);
