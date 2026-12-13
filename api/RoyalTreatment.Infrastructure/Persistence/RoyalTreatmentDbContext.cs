using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RoyalTreatment.Core.Entities;

namespace RoyalTreatment.Infrastructure.Persistence;

public sealed class RoyalTreatmentDbContext(DbContextOptions<RoyalTreatmentDbContext> options)
    : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AppointmentItem> AppointmentItems => Set<AppointmentItem>();
    public DbSet<WeeklyHours> WeeklyHours => Set<WeeklyHours>();
    public DbSet<ScheduleOverride> ScheduleOverrides => Set<ScheduleOverride>();

    /// <summary>Keeps the admin login cookie valid across redeploys.</summary>
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RoyalTreatmentDbContext).Assembly);
    }
}
