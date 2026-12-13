using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Infrastructure.Seed;

namespace RoyalTreatment.Infrastructure.Persistence.Configurations;

public sealed class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> b)
    {
        b.ToTable("services");
        b.HasKey(s => s.Id);
        b.Property(s => s.Id).ValueGeneratedNever();
        b.Property(s => s.Name).HasMaxLength(150).IsRequired();
        b.Property(s => s.Category).HasMaxLength(60).IsRequired();
        b.Property(s => s.Description).HasMaxLength(4000);
        b.HasIndex(s => s.DisplayOrder);

        b.HasData(SeedData.Services());
    }
}

public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> b)
    {
        b.ToTable("appointments");
        b.HasKey(a => a.Id);
        b.Property(a => a.Id).ValueGeneratedNever();
        b.Property(a => a.ConfirmationCode).HasMaxLength(12).IsRequired();
        b.Property(a => a.ManageToken).HasMaxLength(64).IsRequired();
        b.Property(a => a.FirstName).HasMaxLength(50).IsRequired();
        b.Property(a => a.LastName).HasMaxLength(50).IsRequired();
        b.Property(a => a.Phone).HasMaxLength(10).IsRequired();
        b.Property(a => a.Notes).HasMaxLength(500);
        b.Property(a => a.IdempotencyKey).HasMaxLength(100);

        // Enums as strings so reordering them never corrupts data
        b.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        b.Property(a => a.Source).HasConversion<string>().HasMaxLength(20);

        b.HasIndex(a => a.ConfirmationCode).IsUnique();
        b.HasIndex(a => a.ManageToken).IsUnique();
        b.HasIndex(a => a.IdempotencyKey).IsUnique().HasFilter("\"IdempotencyKey\" IS NOT NULL");
        b.HasIndex(a => new { a.StartsAt, a.EndsAt });

        b.HasMany(a => a.Items)
            .WithOne()
            .HasForeignKey(i => i.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // The no-overlap EXCLUDE constraint is added in the migration (raw SQL):
        //   EXCLUDE USING gist (tstzrange("StartsAt", "EndsAt", '[)') WITH &&) WHERE ("Status" = 'Booked')
    }
}

public sealed class AppointmentItemConfiguration : IEntityTypeConfiguration<AppointmentItem>
{
    public void Configure(EntityTypeBuilder<AppointmentItem> b)
    {
        b.ToTable("appointment_items");
        b.HasKey(i => i.Id);
        b.Property(i => i.Id).ValueGeneratedNever();
        b.Property(i => i.ServiceName).HasMaxLength(150).IsRequired();
        b.HasIndex(i => i.AppointmentId);
        b.HasIndex(i => i.ServiceId);
    }
}

public sealed class WeeklyHoursConfiguration : IEntityTypeConfiguration<WeeklyHours>
{
    public void Configure(EntityTypeBuilder<WeeklyHours> b)
    {
        b.ToTable("weekly_hours");
        b.HasKey(w => w.DayOfWeek);
        b.Property(w => w.DayOfWeek).ValueGeneratedNever();
        b.HasData(SeedData.WeeklyHours());
    }
}

public sealed class ScheduleOverrideConfiguration : IEntityTypeConfiguration<ScheduleOverride>
{
    public void Configure(EntityTypeBuilder<ScheduleOverride> b)
    {
        b.ToTable("schedule_overrides");
        b.HasKey(o => o.Date);
        b.Property(o => o.Note).HasMaxLength(100);
    }
}
