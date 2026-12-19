using ApartmentManagement.Infrastructure.Persistence.Context;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ApartmentManagement.Infrastructure.Persistence;

/// <summary>
/// Yalnızca "dotnet ef" araçları (migrations add / database update) tarafından kullanılır.
/// Böylece ayrı bir başlangıç (startup) projesine gerek kalmaz.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(DatabasePaths.GetDefaultConnectionString())
            .Options;

        return new AppDbContext(options);
    }
}