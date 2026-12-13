using RoyalTreatment.Core.Entities;

namespace RoyalTreatment.Core.Interfaces;

public interface IServiceRepository
{
    Task<List<Service>> GetActiveAsync(CancellationToken ct = default);
    Task<List<Service>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default);
}

public interface IAppointmentRepository
{
    /// <summary>Booked (not cancelled) appointments that overlap [fromUtc, toUtc).</summary>
    Task<List<Appointment>> GetBookedOverlappingAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default);

    /// <summary>Appointments overlapping the range, with items, for the admin calendar.</summary>
    Task<List<Appointment>> GetForRangeAsync(DateTime fromUtc, DateTime toUtc, bool includeCancelled, CancellationToken ct = default);

    Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Appointment?> GetByManageTokenAsync(string token, CancellationToken ct = default);
    Task<Appointment?> GetByIdempotencyKeyAsync(string key, CancellationToken ct = default);
    Task<bool> ConfirmationCodeExistsAsync(string code, CancellationToken ct = default);

    /// <summary>Inserts and saves. Throws <see cref="Errors.SlotConflictException"/> when the time overlaps.</summary>
    Task AddAsync(Appointment appointment, CancellationToken ct = default);

    /// <summary>Saves changes to a tracked appointment (items may be replaced). Same overlap behavior.</summary>
    Task UpdateAsync(Appointment appointment, CancellationToken ct = default);
}

public interface IScheduleRepository
{
    Task<List<WeeklyHours>> GetWeeklyAsync(CancellationToken ct = default);
    Task<List<ScheduleOverride>> GetOverridesAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task SaveWeeklyAsync(IReadOnlyList<WeeklyHours> days, CancellationToken ct = default);
    Task AddOverridesAsync(IReadOnlyList<ScheduleOverride> items, CancellationToken ct = default);

    /// <summary>Deletes special dates in [from, to]; returns how many were removed.</summary>
    Task<int> RemoveOverridesAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
}
