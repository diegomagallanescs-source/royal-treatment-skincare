using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Enums;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Options;
using RoyalTreatment.Core.Time;
using RoyalTreatment.Services.Availability;
using RoyalTreatment.Services.Booking;
using RoyalTreatment.Services.Catalog;
using RoyalTreatment.Services.Schedule;

namespace RoyalTreatment.Tests.Helpers;

public sealed class FakeClock(DateTime utcNow) : IClock
{
    public DateTime UtcNow { get; set; } = utcNow;
}

public sealed class FakeServiceRepository(IEnumerable<Service> services) : IServiceRepository
{
    private readonly List<Service> _services = services.ToList();

    public Task<List<Service>> GetActiveAsync(CancellationToken ct = default) =>
        Task.FromResult(_services.Where(s => s.IsActive).OrderBy(s => s.DisplayOrder).ToList());

    public Task<List<Service>> GetByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default) =>
        Task.FromResult(_services.Where(s => ids.Contains(s.Id)).ToList());
}

/// <summary>In-memory appointments that also enforces the "no overlap" rule like the real database constraint.</summary>
public sealed class FakeAppointmentRepository : IAppointmentRepository
{
    public List<Appointment> Items { get; } = [];

    /// <summary>Simulates another request winning the race between the API check and the insert.</summary>
    public bool SimulateRaceOnNextAdd { get; set; }

    public Task<List<Appointment>> GetBookedOverlappingAsync(DateTime fromUtc, DateTime toUtc, CancellationToken ct = default) =>
        Task.FromResult(Items.Where(a => a.Status == AppointmentStatus.Booked && a.StartsAt < toUtc && a.EndsAt > fromUtc).ToList());

    public Task<List<Appointment>> GetForRangeAsync(DateTime fromUtc, DateTime toUtc, bool includeCancelled, CancellationToken ct = default) =>
        Task.FromResult(Items.Where(a => a.StartsAt < toUtc && a.EndsAt > fromUtc && (includeCancelled || a.Status != AppointmentStatus.Cancelled)).ToList());

    public Task<Appointment?> GetByIdAsync(Guid id, CancellationToken ct = default) => Task.FromResult(Items.FirstOrDefault(a => a.Id == id));
    public Task<Appointment?> GetByManageTokenAsync(string token, CancellationToken ct = default) => Task.FromResult(Items.FirstOrDefault(a => a.ManageToken == token));
    public Task<Appointment?> GetByIdempotencyKeyAsync(string key, CancellationToken ct = default) => Task.FromResult(Items.FirstOrDefault(a => a.IdempotencyKey == key));
    public Task<bool> ConfirmationCodeExistsAsync(string code, CancellationToken ct = default) => Task.FromResult(Items.Any(a => a.ConfirmationCode == code));

    public Task AddAsync(Appointment appointment, CancellationToken ct = default)
    {
        if (SimulateRaceOnNextAdd)
        {
            SimulateRaceOnNextAdd = false;
            throw new SlotConflictException();
        }
        if (Items.Any(a => a.Status == AppointmentStatus.Booked && a.StartsAt < appointment.EndsAt && appointment.StartsAt < a.EndsAt))
            throw new SlotConflictException();
        if (appointment.IdempotencyKey is not null && Items.Any(a => a.IdempotencyKey == appointment.IdempotencyKey))
            throw new DuplicateKeyException("IX_appointments_IdempotencyKey");
        Items.Add(appointment);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Appointment appointment, CancellationToken ct = default)
    {
        if (appointment.Status == AppointmentStatus.Booked &&
            Items.Any(a => a.Id != appointment.Id && a.Status == AppointmentStatus.Booked && a.StartsAt < appointment.EndsAt && appointment.StartsAt < a.EndsAt))
            throw new SlotConflictException();
        return Task.CompletedTask;
    }
}

public sealed class FakeScheduleRepository : IScheduleRepository
{
    public List<WeeklyHours> Weekly { get; } =
    [
        new() { DayOfWeek = 0, IsOpen = false, OpenTime = new(10, 0), CloseTime = new(14, 0) },
        new() { DayOfWeek = 1, IsOpen = true, OpenTime = new(11, 0), CloseTime = new(19, 0) },
        new() { DayOfWeek = 2, IsOpen = false, OpenTime = new(10, 0), CloseTime = new(18, 0) },
        new() { DayOfWeek = 3, IsOpen = true, OpenTime = new(11, 0), CloseTime = new(19, 0) },
        new() { DayOfWeek = 4, IsOpen = true, OpenTime = new(10, 0), CloseTime = new(18, 0) },
        new() { DayOfWeek = 5, IsOpen = true, OpenTime = new(10, 0), CloseTime = new(18, 0) },
        new() { DayOfWeek = 6, IsOpen = true, OpenTime = new(10, 0), CloseTime = new(14, 0) },
    ];

    public List<ScheduleOverride> Overrides { get; } = [];

    public Task<List<WeeklyHours>> GetWeeklyAsync(CancellationToken ct = default) => Task.FromResult(Weekly.ToList());
    public Task<List<ScheduleOverride>> GetOverridesAsync(DateOnly from, DateOnly to, CancellationToken ct = default) =>
        Task.FromResult(Overrides.Where(o => o.Date >= from && o.Date <= to).ToList());
    public Task SaveWeeklyAsync(IReadOnlyList<WeeklyHours> days, CancellationToken ct = default)
    {
        Weekly.Clear();
        Weekly.AddRange(days);
        return Task.CompletedTask;
    }
    public Task<bool> OverrideExistsAsync(DateOnly date, CancellationToken ct = default) => Task.FromResult(Overrides.Any(o => o.Date == date));
    public Task AddOverrideAsync(ScheduleOverride item, CancellationToken ct = default)
    {
        Overrides.Add(item);
        return Task.CompletedTask;
    }
    public Task<bool> RemoveOverrideAsync(DateOnly date, CancellationToken ct = default) => Task.FromResult(Overrides.RemoveAll(o => o.Date == date) > 0);
}

/// <summary>Wires the real services together over in-memory fakes.</summary>
public sealed class TestHarness
{
    public const int AcneFacial = 2;           // 60 min, $85
    public const int AcneBlueLight = 3;        // 90 min, $120
    public const int EyeAddOn = 4;             // 30 min, $25
    public const int DermaplaningAddOn = 30;   // 30 min, $55
    public const int Hifu = 31;                // 150 min, from $250

    public static readonly StudioTime Studio = StudioTime.FromId("America/Los_Angeles");

    public FakeClock Clock { get; }
    public FakeAppointmentRepository Appointments { get; } = new();
    public FakeScheduleRepository Schedule { get; } = new();
    public BookingOptions Rules { get; } = new();
    public StudioOptions StudioInfo { get; } = new();

    public CatalogService Catalog { get; }
    public ScheduleService ScheduleService { get; }
    public AvailabilityService Availability { get; }
    public BookingService Booking { get; }
    public RoyalTreatment.Services.Appointments.AppointmentService Admin { get; }

    /// <param name="nowLocal">Studio-local "now". Default: Mon Jan 4 2027, 8:00 AM.</param>
    public TestHarness(DateTime? nowLocal = null)
    {
        var local = nowLocal ?? new DateTime(2027, 1, 4, 8, 0, 0);
        Clock = new FakeClock(Studio.ToUtc(DateOnly.FromDateTime(local), TimeOnly.FromDateTime(local)));

        var services = new FakeServiceRepository(
        [
            Svc(1, "Skin Consultation", 30, 0, false),
            Svc(AcneFacial, "Acne Facial", 60, 8500, false),
            Svc(AcneBlueLight, "Acne Facial with Blue Light Therapy", 90, 12000, false),
            Svc(EyeAddOn, "Eye Peptides/Collagen Treatment (Add-on)", 30, 2500, true),
            Svc(DermaplaningAddOn, "Dermaplaning (Add-on to any facial)", 30, 5500, true),
            Svc(Hifu, "High Intensity Focused Ultrasound", 150, 25000, false, priceFrom: true),
            Svc(99, "Retired Facial", 60, 9000, false, active: false),
        ]);

        var rules = Options.Create(Rules);
        Catalog = new CatalogService(services, rules);
        ScheduleService = new ScheduleService(Schedule, Clock, Studio);
        Availability = new AvailabilityService(Catalog, ScheduleService, Appointments, Clock, Studio, rules);
        Booking = new BookingService(Catalog, Availability, Appointments, Clock, Studio, rules,
            Options.Create(StudioInfo), NullLogger<BookingService>.Instance);
        Admin = new RoyalTreatment.Services.Appointments.AppointmentService(Catalog, Availability, Appointments, Clock, Studio,
            NullLogger<RoyalTreatment.Services.Appointments.AppointmentService>.Instance);
    }

    public static Core.Contracts.CreateBookingRequest Request(int serviceId, string date, string time, params int[] addOns) => new()
    {
        ServiceId = serviceId,
        AddOnIds = addOns.ToList(),
        Date = date,
        StartTime = time,
        FirstName = "Maria",
        LastName = "Lopez",
        Phone = "(909) 555-0123",
    };

    private static Service Svc(int id, string name, int minutes, int cents, bool addOn, bool priceFrom = false, bool active = true) => new()
    {
        Id = id,
        Name = name,
        Category = addOn ? "Add-Ons" : "Facials",
        DurationMinutes = minutes,
        PriceCents = cents,
        PriceFrom = priceFrom,
        IsAddOn = addOn,
        IsActive = active,
        DisplayOrder = id,
    };
}
