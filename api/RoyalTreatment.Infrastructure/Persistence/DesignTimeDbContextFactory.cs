using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RoyalTreatment.Infrastructure.Persistence;

/// <summary>
/// Used only by `dotnet ef migrations add`. It never opens a connection,
/// so no local database is needed to create migrations.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<RoyalTreatmentDbContext>
{
    public RoyalTreatmentDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RoyalTreatmentDbContext>()
            .UseNpgsql("Host=localhost;Database=royaltreatment_design;Username=postgres;Password=postgres")
            .Options;
        return new RoyalTreatmentDbContext(options);
    }
}
