namespace RoyalTreatment.Core.Options;

/// <summary>Booking rules. All configurable via appsettings or env vars (Booking__SlotIntervalMinutes=…).</summary>
public sealed class BookingOptions
{
    public const string Section = "Booking";

    /// <summary>IANA time zone of the studio. All dates/times the API accepts and returns are in this zone.</summary>
    public string TimeZone { get; set; } = "America/Los_Angeles";

    /// <summary>Spacing between offered start times.</summary>
    public int SlotIntervalMinutes { get; set; } = 30;

    /// <summary>Gap kept free after each appointment (room turnover).</summary>
    public int BufferMinutes { get; set; } = 0;

    /// <summary>Customers can't book closer than this to the start time.</summary>
    public int MinNoticeMinutes { get; set; } = 120;

    /// <summary>Customers can't book further ahead than this.</summary>
    public int MaxAdvanceDays { get; set; } = 90;

    /// <summary>Customers can cancel online until this many hours before the appointment.</summary>
    public int CancelCutoffHours { get; set; } = 24;

    /// <summary>Largest date range one availability request may ask for.</summary>
    public int MaxAvailabilityRangeDays { get; set; } = 42;

    /// <summary>Most add-ons allowed on one booking.</summary>
    public int MaxAddOns { get; set; } = 4;
}

/// <summary>Studio details used in calendar invites and messages.</summary>
public sealed class StudioOptions
{
    public const string Section = "Studio";

    public string Name { get; set; } = "Royal Treatment Skincare";
    public string Phone { get; set; } = "(909) 635-5124";
    public string Address { get; set; } = "";

    /// <summary>Public site URL, used to build the manage-booking link in calendar invites.</summary>
    public string PublicSiteUrl { get; set; } = "https://www.royaltreatmentskincare.net";
}
