namespace RoyalTreatment.Core.Contracts;

/// <summary>Admin create/edit. Same choices as a public booking, plus notes and an override.</summary>
public sealed class AdminAppointmentRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Phone { get; set; }
    public int ServiceId { get; set; }
    public List<int>? AddOnIds { get; set; }
    public string? Date { get; set; }
    public string? StartTime { get; set; }
    public string? Notes { get; set; }

    /// <summary>Lets the admin book outside open hours on purpose. Overlaps are still blocked.</summary>
    public bool AllowOutsideHours { get; set; }
}

public sealed record AdminAppointmentDto(
    Guid Id,
    string ConfirmationCode,
    string Status,
    string Source,
    string FirstName,
    string LastName,
    string Phone,
    int ServiceId,
    string ServiceName,
    IReadOnlyList<int> AddOnIds,
    IReadOnlyList<BookingItemDto> Items,
    string Date,
    string StartTime,
    string EndTime,
    int StartMinutes,
    int DurationMinutes,
    string TotalPriceLabel,
    string? Notes,
    DateTimeOffset CreatedAt);

public sealed record WeeklyHoursDto(int DayOfWeek, bool IsOpen, string OpenTime, string CloseTime);

public sealed record ScheduleOverrideDto(string Date, bool IsClosed, string? OpenTime, string? CloseTime, string? Note);

public sealed record ScheduleDto(IReadOnlyList<WeeklyHoursDto> Weekly, IReadOnlyList<ScheduleOverrideDto> Overrides);

public sealed class SaveWeeklyHoursRequest
{
    public List<WeeklyHoursDto>? Days { get; set; }
}

public sealed class AddOverrideRequest
{
    /// <summary>First day, "yyyy-MM-dd".</summary>
    public string? Date { get; set; }

    /// <summary>Optional last day (inclusive) to add a range, e.g. a week off. Omit for one day.</summary>
    public string? EndDate { get; set; }

    public bool IsClosed { get; set; }
    public string? OpenTime { get; set; }
    public string? CloseTime { get; set; }
    public string? Note { get; set; }
}
