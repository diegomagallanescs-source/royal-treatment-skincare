using System.Reflection;
using System.Text.Json;
using RoyalTreatment.Core.Entities;

namespace RoyalTreatment.Infrastructure.Seed;

/// <summary>
/// Initial data, applied once by the first migration. After that the database
/// is the source of truth — editing services.json does NOT change a live database.
/// </summary>
public static class SeedData
{
    // Fixed timestamp: seed data must be identical every time the model is built
    private static readonly DateTime SeededAt = new(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private sealed record SeedService(
        int Id, string Name, string Category, string? Description,
        int DurationMinutes, int PriceCents, bool PriceFrom, bool IsAddOn, bool IsFeatured);

    public static IEnumerable<Service> Services()
    {
        using var stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("RoyalTreatment.Infrastructure.Seed.services.json")
            ?? throw new InvalidOperationException("services.json is not embedded.");

        var items = JsonSerializer.Deserialize<List<SeedService>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("services.json is empty.");

        return items.Select(s => new Service
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category,
            Description = s.Description,
            DurationMinutes = s.DurationMinutes,
            PriceCents = s.PriceCents,
            PriceFrom = s.PriceFrom,
            IsAddOn = s.IsAddOn,
            IsFeatured = s.IsFeatured,
            IsActive = true,
            DisplayOrder = s.Id,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
        });
    }

    /// <summary>Matches the hours on the website: Mon 11–7, Tue closed, Wed 11–7, Thu/Fri 10–6, Sat 10–2, Sun closed.</summary>
    public static IEnumerable<WeeklyHours> WeeklyHours() =>
    [
        Day(0, false, 10, 14),
        Day(1, true, 11, 19),
        Day(2, false, 10, 18),
        Day(3, true, 11, 19),
        Day(4, true, 10, 18),
        Day(5, true, 10, 18),
        Day(6, true, 10, 14),
    ];

    private static WeeklyHours Day(int day, bool open, int from, int to) => new()
    {
        DayOfWeek = day,
        IsOpen = open,
        OpenTime = new TimeOnly(from, 0),
        CloseTime = new TimeOnly(to, 0),
        UpdatedAt = SeededAt,
    };
}
