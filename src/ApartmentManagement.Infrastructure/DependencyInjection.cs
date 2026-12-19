using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Infrastructure.Persistence;
using ApartmentManagement.Infrastructure.Persistence.Context;
using ApartmentManagement.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.Infrastructure;

/// <summary>Infrastructure katmanının servis kayıtları (Dependency Injection).</summary>
public static class DependencyInjection
{
    /// <summary>
    /// SQLite bağlamını, depoları, Unit of Work'ü ve veritabanı başlatıcıyı kaydeder (hepsi Scoped).
    /// </summary>
    /// <param name="services">Servis koleksiyonu.</param>
    /// <param name="connectionString">Boş bırakılırsa <see cref="DatabasePaths.GetDefaultConnectionString"/> kullanılır.</param>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var resolvedConnectionString = string.IsNullOrWhiteSpace(connectionString)
            ? DatabasePaths.GetDefaultConnectionString()
            : connectionString;

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(resolvedConnectionString));

        services.AddScoped<IApartmentRepository, ApartmentRepository>();
        services.AddScoped<IResidentRepository, ResidentRepository>();
        services.AddScoped<IBuildingManagerRepository, BuildingManagerRepository>();
        services.AddScoped<IMaintenanceRequestRepository, MaintenanceRequestRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<DatabaseInitializer>();

        return services;
    }
}