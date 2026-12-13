namespace RoyalTreatment.Core.Entities;

/// <summary>Regular hours for one day of the week (0 = Sunday … 6 = Saturday).</summary>
public class WeeklyHours
{
    public int DayOfWeek { get; set; }
    public bool IsOpen { get; set; }
    public TimeOnly OpenTime { get; set; }
    public TimeOnly CloseTime { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>A specific date that replaces the weekly hours (closed, or custom hours).</summary>
public class ScheduleOverride
{
    public DateOnly Date { get; set; }
    public bool IsClosed { get; set; }
    public TimeOnly? OpenTime { get; set; }
    public TimeOnly? CloseTime { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}
