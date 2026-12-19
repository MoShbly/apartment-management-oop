using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Infrastructure.Persistence.Context;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Repositories;

/// <summary>Daire deposu. Daireler sakinleriyle birlikte yüklenir (sakin sayısı göstermek için).</summary>
public class ApartmentRepository : Repository<Apartment>, IApartmentRepository
{
    public ApartmentRepository(AppDbContext context)
        : base(context)
    {
    }

    public Task<bool> ExistsByNumberAsync(string apartmentNumber, int? excludeId = null, CancellationToken ct = default)
    {
        // Domain numarayı kırpıp büyük harfe çevirerek saklar; karşılaştırma da aynı biçimle yapılır.
        var number = (apartmentNumber ?? string.Empty).Trim().ToUpperInvariant();
        return Set.AnyAsync(a => a.ApartmentNumber == number && (excludeId == null || a.Id != excludeId), ct);
    }

    public async Task<IReadOnlyList<Apartment>> SearchByNumberAsync(string term, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await GetAllAsync(ct);
        }

        // Numaralar büyük harfle saklandığı için arama veritabanında yapılabilir (Contains → instr).
        var normalized = term.Trim().ToUpperInvariant();
        return await ApplyDefaultOrder(Query().Where(a => a.ApartmentNumber.Contains(normalized))).ToListAsync(ct);
    }

    public Task<bool> HasResidentsAsync(int apartmentId, CancellationToken ct = default)
    {
        return Context.Residents.AnyAsync(r => r.ApartmentId == apartmentId, ct);
    }

    public Task<bool> HasRequestsAsync(int apartmentId, CancellationToken ct = default)
    {
        return Context.MaintenanceRequests.AnyAsync(r => r.ApartmentId == apartmentId, ct);
    }

    protected override IQueryable<Apartment> Query() => Set.Include(a => a.Residents);

    protected override IQueryable<Apartment> ApplyDefaultOrder(IQueryable<Apartment> query) =>
        query.OrderBy(a => a.Floor).ThenBy(a => a.ApartmentNumber);
}