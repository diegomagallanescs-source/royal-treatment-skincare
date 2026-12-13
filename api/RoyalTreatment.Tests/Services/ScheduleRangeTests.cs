using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Errors;
using RoyalTreatment.Tests.Helpers;
using static RoyalTreatment.Tests.Helpers.TestHarness;

namespace RoyalTreatment.Tests.Services;

// "Now": Monday Jan 4 2027, 8:00 AM studio time.
public class ScheduleRangeTests
{
    [Fact]
    public async Task AddOverride_DateRange_ClosesEveryDayInIt()
    {
        var h = new TestHarness();
        var schedule = await h.ScheduleService.AddOverrideAsync(new AddOverrideRequest
        {
            Date = "2027-01-06",
            EndDate = "2027-01-09",
            IsClosed = true,
            Note = "Vacation",
        });

        Assert.Equal(["2027-01-06", "2027-01-07", "2027-01-08", "2027-01-09"], schedule.Overrides.Select(o => o.Date));
        Assert.All(schedule.Overrides, o => Assert.Equal("Vacation", o.Note));

        // Customers see no open times on any of those days
        var availability = await h.Availability.GetAvailabilityAsync(AcneFacial, [], "2027-01-06", "2027-01-09");
        Assert.All(availability.Days, d => Assert.Empty(d.Slots));
    }

    [Fact]
    public async Task AddOverride_WithoutEndDate_IsOneDay()
    {
        var h = new TestHarness();
        var schedule = await h.ScheduleService.AddOverrideAsync(new AddOverrideRequest
        {
            Date = "2027-01-07",
            IsClosed = false,
            OpenTime = "12:00",
            CloseTime = "15:00",
        });

        var only = Assert.Single(schedule.Overrides);
        Assert.Equal("12:00", only.OpenTime);
        var availability = await h.Availability.GetAvailabilityAsync(AcneFacial, [], "2027-01-07", "2027-01-07");
        Assert.Equal(["12:00", "12:30", "13:00", "13:30", "14:00"], availability.Days[0].Slots);
    }

    [Fact]
    public async Task AddOverride_RangeOverlappingExistingDate_SavesNothing()
    {
        var h = new TestHarness();
        await h.ScheduleService.AddOverrideAsync(new AddOverrideRequest { Date = "2027-01-08", IsClosed = true });

        var ex = await Assert.ThrowsAsync<BookingException>(() => h.ScheduleService.AddOverrideAsync(
            new AddOverrideRequest { Date = "2027-01-06", EndDate = "2027-01-10", IsClosed = true }));

        Assert.Equal(ErrorCodes.ValidationFailed, ex.Code);
        Assert.Contains("Jan 8", ex.Fields!["date"]);
        Assert.Single(h.Schedule.Overrides);
    }

    [Theory]
    [InlineData("2027-01-10", "2027-01-06")] // end before start
    [InlineData("2027-01-06", "2028-03-01")] // longer than a year
    public async Task AddOverride_BadRange_IsRejected(string from, string to)
    {
        var h = new TestHarness();
        var ex = await Assert.ThrowsAsync<BookingException>(() => h.ScheduleService.AddOverrideAsync(
            new AddOverrideRequest { Date = from, EndDate = to, IsClosed = true }));
        Assert.Contains("endDate", ex.Fields!.Keys);
    }

    [Fact]
    public async Task RemoveOverrides_Range_ReopensThoseDays()
    {
        var h = new TestHarness();
        await h.ScheduleService.AddOverrideAsync(new AddOverrideRequest { Date = "2027-01-06", EndDate = "2027-01-09", IsClosed = true });

        var schedule = await h.ScheduleService.RemoveOverridesAsync("2027-01-06", "2027-01-09");

        Assert.Empty(schedule.Overrides);
        var availability = await h.Availability.GetAvailabilityAsync(AcneFacial, [], "2027-01-07", "2027-01-07");
        Assert.NotEmpty(availability.Days[0].Slots);
    }
}
