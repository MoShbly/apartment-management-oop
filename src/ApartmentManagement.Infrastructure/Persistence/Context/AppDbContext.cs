using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Infrastructure.Persistence.Converters;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ApartmentManagement.Infrastructure.Persistence.Context;

/// <summary>
/// EF Core veritabanı bağlamı (SQLite). Tablo eşlemeleri her varlık için ayrı
/// <see cref="IEntityTypeConfiguration{TEntity}"/> sınıflarında tutulur (Configurations klasörü).
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        // İlişki kontrolleri Remove() anında değil SaveChanges sırasında yapılsın; böylece
        // olası hatalar tek noktada (UnitOfWork) yakalanıp Türkçe mesaja çevrilebilir.
        ChangeTracker.CascadeDeleteTiming = CascadeTiming.OnSaveChanges;
        ChangeTracker.DeleteOrphansTiming = CascadeTiming.OnSaveChanges;
    }

    public DbSet<Apartment> Apartments => Set<Apartment>();

    /// <summary>TPH: Resident ve BuildingManager aynı "People" tablosunda tutulur (polimorfik sorgu).</summary>
    public DbSet<Person> People => Set<Person>();

    public DbSet<Resident> Residents => Set<Resident>();

    public DbSet<BuildingManager> BuildingManagers => Set<BuildingManager>();

    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQLite tarih türü tutmaz (metin olarak saklar) ve DateTimeKind bilgisini kaybeder.
        // Bu dönüştürücü tüm tarihleri UTC olarak yazar ve okurken yeniden UTC olarak işaretler.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }
}