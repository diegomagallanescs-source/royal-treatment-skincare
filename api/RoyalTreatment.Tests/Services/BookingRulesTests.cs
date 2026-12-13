using RoyalTreatment.Core.Enums;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Services.Availability;
using RoyalTreatment.Services.Common;
using RoyalTreatment.Tests.Helpers;
using static RoyalTreatment.Tests.Helpers.TestHarness;

namespace RoyalTreatment.Tests.Services;

// "Now" in every test: Monday Jan 4 2027, 8:00 AM studio time.
// Week: Mon 11–7, Tue closed, Wed 11–7, Thu/Fri 10–6, Sat 10–2, Sun closed.

public class CatalogTests
{
    [Fact]
    public async Task Resolve_TreatmentWithAddOns_SumsDurationAndPrice()
    {
        var h = new TestHarness();
        var sel = await h.Catalog.ResolveAsync(AcneFacial, [DermaplaningAddOn, EyeAddOn]);

        Assert.Equal(120, sel.TotalMinutes);
        Assert.Equal(8500 + 5500 + 2500, sel.TotalPriceCents);
        Assert.Equal(AcneFacial, sel.Main.Id);
        Assert.Equal(3, sel.Items.Count);
    }

    [Fact]
    public async Task Resolve_AddOnAsMainTreatment_IsRejected()
    {
        var h = new TestHarness();
        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Catalog.ResolveAsync(EyeAddOn, []));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
    }

    [Fact]
    public async Task Resolve_TreatmentUsedAsAddOn_IsRejected()
    {
        var h = new TestHarness();
        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Catalog.ResolveAsync(AcneFacial, [AcneBlueLight]));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
    }

    [Fact]
    public async Task Resolve_DuplicateAddOn_IsRejected()
    {
        var h = new TestHarness();
        await Assert.ThrowsAsync<BookingException>(() => h.Catalog.ResolveAsync(AcneFacial, [EyeAddOn, EyeAddOn]));
    }

    [Theory]
    [InlineData(99)]   // inactive
    [InlineData(555)]  // doesn't exist
    public async Task Resolve_UnavailableService_IsRejected(int id)
    {
        var h = new TestHarness();
        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Catalog.ResolveAsync(id, []));
        Assert.Equal(ErrorCodes.ServiceUnavailable, ex.Code);
    }
}

public class SlotCalculatorTests
{
    private static readonly DateOnly Thursday = new(2027, 1, 7);
    private static readonly DayHours TenToSix = new(true, new(10, 0), new(18, 0), null);

    [Fact]
    public void ComputeSlots_EmptyDay_LastSlotLeavesRoomForWholeTreatment()
    {
        var slots = SlotCalculator.ComputeSlots(Thursday, TenToSix, [], 90, 30, 0, DateTime.MinValue, Studio);

        Assert.Equal(new TimeOnly(10, 0), slots.First());
        Assert.Equal(new TimeOnly(16, 30), slots.Last()); // 4:30 + 90 min = 6:00 close
    }

    [Fact]
    public void ComputeSlots_ExistingAppointment_BlocksEveryOverlappingStart()
    {
        // Booked 12:00–1:00 PM
        var busy = new BusyRange(Studio.ToUtc(Thursday, new(12, 0)), Studio.ToUtc(Thursday, new(13, 0)));
        var slots = SlotCalculator.ComputeSlots(Thursday, TenToSix, [busy], 90, 30, 0, DateTime.MinValue, Studio);

        Assert.Contains(new TimeOnly(10, 30), slots);       // 10:30–12:00 ends exactly at the booking
        Assert.DoesNotContain(new TimeOnly(11, 0), slots);  // 11:00–12:30 overlaps
        Assert.DoesNotContain(new TimeOnly(12, 30), slots);
        Assert.Contains(new TimeOnly(13, 0), slots);        // starts exactly when it ends
    }

    [Fact]
    public void ComputeSlots_WithBuffer_KeepsGapAfterAppointment()
    {
        var busy = new BusyRange(Studio.ToUtc(Thursday, new(12, 0)), Studio.ToUtc(Thursday, new(13, 0)));
        var slots = SlotCalculator.ComputeSlots(Thursday, TenToSix, [busy], 60, 30, 15, DateTime.MinValue, Studio);

        Assert.DoesNotContain(new TimeOnly(13, 0), slots);
        Assert.Contains(new TimeOnly(13, 30), slots);
        Assert.DoesNotContain(new TimeOnly(11, 0), slots); // 11:00–12:00 + 15 min buffer touches 12:00
    }

    [Fact]
    public void ComputeSlots_ClosedDay_HasNoSlots()
    {
        var closed = new DayHours(false, default, default, null);
        Assert.Empty(SlotCalculator.ComputeSlots(Thursday, closed, [], 60, 30, 0, DateTime.MinValue, Studio));
    }

    [Fact]
    public void ComputeSlots_TreatmentLongerThanDay_HasNoSlots()
    {
        var saturday = new DayHours(true, new(10, 0), new(14, 0), null);
        Assert.Empty(SlotCalculator.ComputeSlots(new DateOnly(2027, 1, 9), saturday, [], 300, 30, 0, DateTime.MinValue, Studio));
    }
}

public class AvailabilityTests
{
    [Fact]
    public async Task Availability_AddOnsLengthenTheTreatment_FewerSlots()
    {
        var h = new TestHarness();
        var plain = await h.Availability.GetAvailabilityAsync(AcneFacial, [], "2027-01-09", "2027-01-09");
        var withAddOns = await h.Availability.GetAvailabilityAsync(AcneFacial, [EyeAddOn, DermaplaningAddOn], "2027-01-09", "2027-01-09");

        // Saturday 10–2: 60 min fits 10:00..1:00, 120 min fits 10:00..12:00
        Assert.Equal(["10:00", "10:30", "11:00", "11:30", "12:00", "12:30", "13:00"], plain.Days[0].Slots);
        Assert.Equal(["10:00", "10:30", "11:00", "11:30", "12:00"], withAddOns.Days[0].Slots);
        Assert.Equal(120, withAddOns.TotalMinutes);
        Assert.Equal("$165", withAddOns.TotalPriceLabel);
    }

    [Fact]
    public async Task Availability_RespectsMinimumNotice()
    {
        var h = new TestHarness(new DateTime(2027, 1, 4, 11, 15, 0)); // Mon 11:15 AM, 2h notice → 1:15 PM
        var result = await h.Availability.GetAvailabilityAsync(AcneFacial, [], "2027-01-04", "2027-01-04");

        Assert.Equal("13:30", result.Days[0].Slots.First());
    }

    [Fact]
    public async Task Availability_SpecialClosedDate_HasNoSlots()
    {
        var h = new TestHarness();
        h.Schedule.Overrides.Add(new() { Date = new(2027, 1, 7), IsClosed = true });
        var result = await h.Availability.GetAvailabilityAsync(AcneFacial, [], "2027-01-06", "2027-01-07");

        Assert.NotEmpty(result.Days[0].Slots);
        Assert.False(result.Days[1].IsOpen);
        Assert.Empty(result.Days[1].Slots);
    }

    [Fact]
    public async Task Availability_PastDaysInRange_HaveNoSlots()
    {
        var h = new TestHarness();
        var result = await h.Availability.GetAvailabilityAsync(AcneFacial, [], "2027-01-01", "2027-01-04");
        Assert.All(result.Days.Take(3), d => Assert.Empty(d.Slots));
    }
}

public class BookingTests
{
    [Fact]
    public async Task Create_ValidRequest_StoresTotalsFromServerNotClient()
    {
        var h = new TestHarness();
        var booking = await h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00", DermaplaningAddOn), "key-1");

        Assert.Equal("10:00", booking.StartTime);
        Assert.Equal("11:30", booking.EndTime);
        Assert.Equal(90, booking.TotalMinutes);
        Assert.Equal("$140", booking.TotalPriceLabel);
        Assert.Matches("^RT-[A-Z0-9]{6}$", booking.ConfirmationCode);

        var stored = Assert.Single(h.Appointments.Items);
        Assert.Equal("9095550123", stored.Phone);
        Assert.Equal(2, stored.Items.Count);
        Assert.Equal(AppointmentSource.Online, stored.Source);
    }

    [Fact]
    public async Task Create_StaleSlotAlreadyTaken_ReturnsSlotUnavailable()
    {
        var h = new TestHarness();
        await h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00"), null);

        // Second customer had the page open with 10:30 still showing
        var ex = await Assert.ThrowsAsync<BookingException>(() =>
            h.Booking.CreateAsync(Request(AcneBlueLight, "2027-01-07", "10:30"), null));
        Assert.Equal(ErrorCodes.SlotUnavailable, ex.Code);
        Assert.Equal(409, ex.StatusCode);
    }

    [Fact]
    public async Task Create_RaceLostAtDatabase_ReturnsSlotUnavailable()
    {
        var h = new TestHarness();
        h.Appointments.SimulateRaceOnNextAdd = true; // passes the API check, then the DB constraint rejects it

        var ex = await Assert.ThrowsAsync<BookingException>(() =>
            h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00"), null));
        Assert.Equal(ErrorCodes.SlotUnavailable, ex.Code);
        Assert.Empty(h.Appointments.Items);
    }

    [Fact]
    public async Task Create_SameIdempotencyKeyTwice_BooksOnce()
    {
        var h = new TestHarness();
        var first = await h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00"), "double-tap");
        var second = await h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00"), "double-tap");

        Assert.Equal(first.ConfirmationCode, second.ConfirmationCode);
        Assert.Single(h.Appointments.Items);
    }

    [Theory]
    [InlineData("2027-01-05", "11:00", ErrorCodes.OutsideHours)]  // Tuesday: closed
    [InlineData("2027-01-09", "13:30", ErrorCodes.OutsideHours)]  // Sat closes 2:00; 60 min doesn't fit
    [InlineData("2027-01-04", "09:00", ErrorCodes.InThePast)]     // earlier today
    [InlineData("2027-01-04", "11:00", ErrorCodes.TooSoon)]       // within 2h notice... (Mon opens 11)
    [InlineData("2027-06-01", "11:00", ErrorCodes.TooFarAhead)]   // > 90 days
    public async Task Create_BreaksARule_ReturnsClearCode(string date, string time, string code)
    {
        var h = new TestHarness(new DateTime(2027, 1, 4, 10, 0, 0));
        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Booking.CreateAsync(Request(AcneFacial, date, time), null));
        Assert.Equal(code, ex.Code);
    }

    [Fact]
    public async Task Create_OffGridTime_IsRejected()
    {
        var h = new TestHarness();
        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:15"), null));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
    }

    [Fact]
    public async Task Create_BadDetails_ReturnsEveryFieldError()
    {
        var h = new TestHarness();
        var request = Request(AcneFacial, "2027-01-07", "10:00");
        request.FirstName = "<script>";
        request.LastName = "";
        request.Phone = "123";

        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Booking.CreateAsync(request, null));
        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.NotNull(ex.Fields);
        Assert.Contains("firstName", ex.Fields!.Keys);
        Assert.Contains("lastName", ex.Fields.Keys);
        Assert.Contains("phone", ex.Fields.Keys);
    }

    [Fact]
    public async Task Create_HoneypotFilled_IsRejected()
    {
        var h = new TestHarness();
        var request = Request(AcneFacial, "2027-01-07", "10:00");
        request.Website = "http://spam.example";

        await Assert.ThrowsAsync<BookingException>(() => h.Booking.CreateAsync(request, null));
        Assert.Empty(h.Appointments.Items);
    }

    [Fact]
    public async Task Cancel_FreesTheSlotForSomeoneElse()
    {
        var h = new TestHarness();
        var booking = await h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00"), null);
        var cancelled = await h.Booking.CancelAsync(booking.ManageToken);
        Assert.Equal("Cancelled", cancelled.Status);

        var again = await h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00"), null);
        Assert.Equal("Booked", again.Status);
    }

    [Fact]
    public async Task Cancel_InsideCutoff_TellsCustomerToCall()
    {
        var h = new TestHarness();
        var booking = await h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00"), null);
        h.Clock.UtcNow = Studio.ToUtc(new DateOnly(2027, 1, 6), new TimeOnly(12, 0)); // 22h before

        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Booking.CancelAsync(booking.ManageToken));
        Assert.Equal(ErrorCodes.CancelTooLate, ex.Code);
        Assert.Contains("(909) 635-5124", ex.Message);
    }

    [Theory]
    [InlineData("not-a-token")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    public async Task Get_UnknownToken_IsNotFound(string token)
    {
        var h = new TestHarness();
        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Booking.GetAsync(token));
        Assert.Equal(ErrorCodes.NotFound, ex.Code);
    }

    [Fact]
    public async Task CalendarFile_ContainsUtcTimesAndManageLink()
    {
        var h = new TestHarness();
        var booking = await h.Booking.CreateAsync(Request(AcneFacial, "2027-01-07", "10:00"), null);
        var ics = await h.Booking.GetCalendarFileAsync(booking.ManageToken);

        Assert.Contains("DTSTART:20270107T180000Z", ics); // 10:00 PST = 18:00 UTC
        Assert.Contains("DTEND:20270107T190000Z", ics);
        Assert.Contains("BEGIN:VEVENT", ics);
    }
}

public class AdminAppointmentTests
{
    private static Core.Contracts.AdminAppointmentRequest AdminRequest(string date, string time, int service = AcneFacial, bool outside = false) => new()
    {
        FirstName = "Ana",
        LastName = "Ruiz",
        Phone = "9095550199",
        ServiceId = service,
        AddOnIds = [],
        Date = date,
        StartTime = time,
        AllowOutsideHours = outside,
    };

    [Fact]
    public async Task Admin_CanBookOutsideHours_WhenAllowed()
    {
        var h = new TestHarness();
        await Assert.ThrowsAsync<BookingException>(() => h.Admin.CreateAsync(AdminRequest("2027-01-05", "12:00")));
        var created = await h.Admin.CreateAsync(AdminRequest("2027-01-05", "12:00", outside: true));
        Assert.Equal("Admin", created.Source);
    }

    [Fact]
    public async Task Admin_StillCannotOverlap()
    {
        var h = new TestHarness();
        await h.Admin.CreateAsync(AdminRequest("2027-01-07", "10:00"));
        var ex = await Assert.ThrowsAsync<BookingException>(() => h.Admin.CreateAsync(AdminRequest("2027-01-07", "10:30", outside: true)));
        Assert.Equal(ErrorCodes.SlotUnavailable, ex.Code);
    }

    [Fact]
    public async Task Admin_EditMovesAppointment_WithoutConflictingWithItself()
    {
        var h = new TestHarness();
        var created = await h.Admin.CreateAsync(AdminRequest("2027-01-07", "10:00"));
        var moved = await h.Admin.UpdateAsync(created.Id, AdminRequest("2027-01-07", "10:30", AcneBlueLight));

        Assert.Equal("10:30", moved.StartTime);
        Assert.Equal("12:00", moved.EndTime);
        Assert.Equal(AcneBlueLight, moved.ServiceId);
    }

    [Fact]
    public async Task Admin_Delete_IsSoftAndIdempotent()
    {
        var h = new TestHarness();
        var created = await h.Admin.CreateAsync(AdminRequest("2027-01-07", "10:00"));
        await h.Admin.DeleteAsync(created.Id);
        await h.Admin.DeleteAsync(created.Id);

        var stored = Assert.Single(h.Appointments.Items);
        Assert.Equal(AppointmentStatus.Cancelled, stored.Status);
        Assert.Empty(await h.Admin.ListAsync("2027-01-07", "2027-01-07", includeCancelled: false));
    }
}

public class InputValidatorTests
{
    [Theory]
    [InlineData("(909) 555-0123", "9095550123")]
    [InlineData("1-909-555-0123", "9095550123")]
    [InlineData("909.555.0123", "9095550123")]
    [InlineData("123", null)]
    [InlineData("0095550123", null)]
    public void NormalizePhone_HandlesCommonFormats(string input, string? expected) =>
        Assert.Equal(expected, InputValidator.NormalizePhone(input));

    [Theory]
    [InlineData("María José")]
    [InlineData("O'Brien")]
    [InlineData("Anne-Marie")]
    public void Names_AllowRealNames(string name) =>
        InputValidator.Validate(name, "Lopez", "9095550123", "2027-01-07", "10:00");

    [Theory]
    [InlineData("<b>hi</b>")]
    [InlineData("Robert'); DROP TABLE appointments;--")]
    [InlineData("12345")]
    public void Names_RejectMarkupAndCode(string name) =>
        Assert.Throws<BookingException>(() => InputValidator.Validate(name, "Lopez", "9095550123", "2027-01-07", "10:00"));
}
