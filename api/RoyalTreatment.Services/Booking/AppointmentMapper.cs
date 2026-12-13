using RoyalTreatment.Core.Contracts;
using RoyalTreatment.Core.Entities;
using RoyalTreatment.Core.Enums;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Core.Time;
using RoyalTreatment.Services.Common;

namespace RoyalTreatment.Services.Booking;

/// <summary>Entity ↔ DTO mapping shared by the public booking and admin services.</summary>
public static class AppointmentMapper
{
    public static List<AppointmentItem> ToItems(ServiceSelection selection) =>
        selection.Items.Select((s, i) => new AppointmentItem
        {
            Id = Guid.NewGuid(),
            ServiceId = s.Id,
            ServiceName = s.Name,
            DurationMinutes = s.DurationMinutes,
            PriceCents = s.PriceCents,
            PriceFrom = s.PriceFrom,
            IsAddOn = s.IsAddOn,
            SortOrder = i,
        }).ToList();

    public static void ApplySelection(Appointment a, ServiceSelection selection, DateTime startUtc)
    {
        a.Items = ToItems(selection);
        foreach (var item in a.Items) item.AppointmentId = a.Id;
        a.StartsAt = startUtc;
        a.EndsAt = startUtc.AddMinutes(selection.TotalMinutes);
        a.TotalMinutes = selection.TotalMinutes;
        a.TotalPriceCents = selection.TotalPriceCents;
        a.TotalPriceFrom = selection.TotalPriceFrom;
    }

    public static BookingItemDto ToItemDto(AppointmentItem i) => new(
        i.ServiceId, i.ServiceName, i.DurationMinutes, Labels.Duration(i.DurationMinutes),
        Labels.Price(i.PriceCents, i.PriceFrom), i.IsAddOn);

    public static BookingDto ToBookingDto(Appointment a, StudioTime studio, bool canCancel, string? cancelPolicy)
    {
        var start = studio.ToLocal(a.StartsAt);
        var end = studio.ToLocal(a.EndsAt);
        return new BookingDto(
            a.ConfirmationCode,
            a.ManageToken,
            a.Status.ToString(),
            a.FirstName,
            a.LastName,
            StudioTime.FormatDate(DateOnly.FromDateTime(start)),
            StudioTime.FormatTime(TimeOnly.FromDateTime(start)),
            StudioTime.FormatTime(TimeOnly.FromDateTime(end)),
            studio.ToOffset(a.StartsAt),
            studio.ToOffset(a.EndsAt),
            a.TotalMinutes,
            Labels.Duration(a.TotalMinutes),
            Labels.Price(a.TotalPriceCents, a.TotalPriceFrom),
            a.Items.OrderBy(i => i.SortOrder).Select(ToItemDto).ToList(),
            canCancel,
            cancelPolicy);
    }

    public static AdminAppointmentDto ToAdminDto(Appointment a, StudioTime studio)
    {
        var start = studio.ToLocal(a.StartsAt);
        var end = studio.ToLocal(a.EndsAt);
        var items = a.Items.OrderBy(i => i.SortOrder).ToList();
        var main = items.FirstOrDefault(i => !i.IsAddOn) ?? items.FirstOrDefault();

        return new AdminAppointmentDto(
            a.Id,
            a.ConfirmationCode,
            a.Status.ToString(),
            a.Source.ToString(),
            a.FirstName,
            a.LastName,
            InputValidator.FormatPhone(a.Phone),
            main?.ServiceId ?? 0,
            main?.ServiceName ?? "",
            items.Where(i => i.IsAddOn).Select(i => i.ServiceId).ToList(),
            items.Select(ToItemDto).ToList(),
            StudioTime.FormatDate(DateOnly.FromDateTime(start)),
            StudioTime.FormatTime(TimeOnly.FromDateTime(start)),
            StudioTime.FormatTime(TimeOnly.FromDateTime(end)),
            start.Hour * 60 + start.Minute,
            a.TotalMinutes,
            Labels.Price(a.TotalPriceCents, a.TotalPriceFrom),
            a.Notes,
            studio.ToOffset(a.CreatedAt));
    }

    public static bool IsActive(Appointment a) => a.Status == AppointmentStatus.Booked;
}
