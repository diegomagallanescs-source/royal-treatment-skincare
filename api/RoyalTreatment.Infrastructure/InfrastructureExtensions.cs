using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using RoyalTreatment.Core.Interfaces;
using RoyalTreatment.Infrastructure.Persistence;
using RoyalTreatment.Infrastructure.Repositories;

namespace RoyalTreatment.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = ResolveConnectionString(config);

        services.AddDbContext<RoyalTreatmentDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure(3)));

        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IScheduleRepository, ScheduleRepository>();
        return services;
    }

    /// <summary>
    /// Railway provides DATABASE_URL as postgresql://user:pass@host:port/db.
    /// ConnectionStrings:DefaultConnection (key=value format) wins if set.
    /// </summary>
    public static string ResolveConnectionString(IConfiguration config)
    {
        var explicitConnection = config.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(explicitConnection)) return explicitConnection;

        var url = config["DATABASE_URL"]?.Trim();
        if (string.IsNullOrWhiteSpace(url))
        {
            // Fail loudly instead of silently trying localhost. (Migrations use
            // DesignTimeDbContextFactory, which doesn't come through here.)
            throw new InvalidOperationException(
                "No database configured. Set the DATABASE_URL environment variable on this service " +
                "(on Railway: ${{Postgres.DATABASE_URL}}), or ConnectionStrings__DefaultConnection.");
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Scheme != "postgres" && uri.Scheme != "postgresql"))
        {
            throw new InvalidOperationException(
                "DATABASE_URL must look like postgresql://user:password@host:5432/database.");
        }

        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
            // Railway's private network doesn't use TLS; public proxy URLs do. Prefer works for both.
            SslMode = SslMode.Prefer,
        };
        return builder.ConnectionString;
    }
}
