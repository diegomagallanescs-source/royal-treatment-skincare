using Microsoft.Extensions.DependencyInjection;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Services.Appointments;
using RoyalTreatment.Services.Availability;
using RoyalTreatment.Services.Booking;
using RoyalTreatment.Services.Catalog;
using RoyalTreatment.Services.Schedule;

namespace RoyalTreatment.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBookingServices(this IServiceCollection services)
    {
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
