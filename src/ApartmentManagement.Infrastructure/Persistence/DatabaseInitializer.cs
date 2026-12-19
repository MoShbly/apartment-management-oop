using ApartmentManagement.Infrastructure.Persistence.Context;
using ApartmentManagement.Infrastructure.Persistence.Seed;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Persistence;

/// <summary>
/// Uygulama açılışında çağrılır: bekleyen migration'ları uygular, ardından örnek verileri ekler.
/// Birden çok kez çağrılması güvenlidir (idempotent).
/// </summary>
public class DatabaseInitializer
{
    private readonly AppDbContext _context;

    public DatabaseInitializer(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Veritabanını oluşturur/günceller. Örnek veri eklendiyse true döner.</summary>
    /// <param name="seedSampleData">false verilirse yalnızca şema oluşturulur.</param>
    /// <param name="ct">İptal belirteci.</param>
    public async Task<bool> InitializeAsync(bool seedSampleData = true, CancellationToken ct = default)
    {
        await _context.Database.MigrateAsync(ct);

        return seedSampleData && await DbSeeder.SeedAsync(_context, ct);
    }
}