using Microsoft.EntityFrameworkCore;
using Npgsql;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Enums;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Infrastructure.Persistence;

namespace RoyalTreatment.Infrastructure.Repositories;

public sealed class ServiceRepository(RoyalTreatmentDbContext db) : IServiceRepository
{
    public Task<List<Service>> GetActiveAsync(CancellationToken ct = default) =>
        db.Services.AsNoTracking().Where(s => s.IsActive).OrderBy(s => s.DisplayOrder).ToListAsync(ct);

    public Task<List<Service>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default) =>
        db.Services.AsNoTracking().Where(s => ids.Contains(s.Id)).ToListAsync(ct);
}

public sealed class AppointmentRepository(RoyalTreatmentDbContext db) : IAppointmentRepository
{
    // Postgres error codes
    private const string ExclusionViolation = "23P01";
    private const string UniqueViolation = "23505";

    public Task<List<Appointment>> GetBookedOverlappingAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default) =>
        db.Appointments.AsNoTracking()
            .Where(a => a.Status == AppointmentStatus.Booked && a.StartsAt < toUtc && a.EndsAt > fromUtc)
            .ToListAsync(ct);

    public Task<List<Appointment>> GetForRangeAsync(DateTime fromUtc, DateTime toUtc, bool includeCancelled, CancellationToken ct = default) =>
        db.Appointments.AsNoTracking()
            .Include(a => a.Items)
            .Where(a => a.StartsAt < toUtc && a.EndsAt > fromUtc)
            .Where(a => includeCancelled || a.Status != AppointmentStatus.Cancelled)
            .OrderBy(a => a.StartsAt)
            .ToListAsync(ct);

    public Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        db.Appointments.Include(a => a.Items).FirstOrDefaultAsync(a => a.Id == id, ct);

    public Task<Appointment?> GetByManageTokenAsync(string token, CancellationToken ct = default) =>
        db.Appointments.Include(a => a.Items).FirstOrDefaultAsync(a => a.ManageToken == token, ct);

    public Task<Appointment?> GetByIdempotencyKeyAsync(string key, CancellationToken ct = default) =>
        db.Appointments.AsNoTracking().Include(a => a.Items).FirstOrDefaultAsync(a => a.IdempotencyKey == key, ct);

    public Task<bool> ConfirmationCodeExistsAsync(string code, CancellationToken ct = default) =>
        db.Appointments.AnyAsync(a => a.ConfirmationCode == code, ct);

    public async Task AddAsync(Appointment appointment, CancellationToken ct = default)
    {
        db.Appointments.Add(appointment);
        await SaveAsync(ct);
    }

    public async Task UpdateAsync(Appointment appointment, CancellationToken ct = default)
    {
        // Items may have been replaced with a new list: remove the old rows explicitly
        var currentIds = appointment.Items.Select(i => i.Id).ToHashSet();
        var stale = await db.AppointmentItems
            .Where(i => i.AppointmentId == appointment.Id && !currentIds.Contains(i.Id))
            .ToListAsync(ct);
        db.AppointmentItems.RemoveRange(stale);

        foreach (var item in appointment.Items)
        {
            var entry = db.Entry(item);
            if (entry.State == EntityState.Detached) db.AppointmentItems.Add(item);
        }

        await SaveAsync(ct);
    }

    private async Task SaveAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pg)
        {
            db.ChangeTracker.Clear();
            throw pg.SqlState switch
            {
                ExclusionViolation => new SlotConflictException(),
                UniqueViolation => new DuplicateKeyException(pg.ConstraintName ?? "unique"),
                _ => ex,
            };
        }
    }
}

public sealed class ScheduleRepository(RoyalTreatmentDbContext db) : IScheduleRepository
{
    public Task<List<WeeklyHours>> GetWeeklyAsync(CancellationToken ct = default) =>
        db.WeeklyHours.AsNoTracking().OrderBy(w => w.DayOfWeek).ToListAsync(ct);

    public Task<List<ScheduleOverride>> GetOverridesAsync(DateOnly from, DateOnly to, CancellationToken ct = default) =>
        db.ScheduleOverrides.AsNoTracking().Where(o => o.Date >= from && o.Date <= to).OrderBy(o => o.Date).ToListAsync(ct);

    public async Task SaveWeeklyAsync(IReadOnlyList<WeeklyHours> days, CancellationToken ct = default)
    {
        var existing = await db.WeeklyHours.ToDictionaryAsync(w => w.DayOfWeek, ct);
        foreach (var d in days)
        {
            if (existing.TryGetValue(d.DayOfWeek, out var row))
            {
                row.IsOpen = d.IsOpen;
                row.OpenTime = d.OpenTime;
                row.CloseTime = d.CloseTime;
                row.UpdatedAt = d.UpdatedAt;
            }
            else
            {
                db.WeeklyHours.Add(d);
            }
        }
        await db.SaveChangesAsync(ct);
    }

    public Task<bool> OverrideExistsAsync(DateOnly date, CancellationToken ct = default) =>
        db.ScheduleOverrides.AnyAsync(o => o.Date == date, ct);

    public async Task AddOverrideAsync(ScheduleOverride item, CancellationToken ct = default)
    {
        db.ScheduleOverrides.Add(item);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> RemoveOverrideAsync(DateOnly date, CancellationToken ct = default) =>
        await db.ScheduleOverrides.Where(o => o.Date == date).ExecuteDeleteAsync(ct) > 0;
}
