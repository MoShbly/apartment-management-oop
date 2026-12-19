using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Infrastructure.Persistence.Context;
using ApartmentManagement.Infrastructure.Search;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Repositories;

/// <summary>Sakin deposu. Sakinler daireleriyle birlikte yüklenir (daire numarasını göstermek için).</summary>
public class ResidentRepository : Repository<Resident>, IResidentRepository
{
    public ResidentRepository(AppDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Ad, soyad, ad-soyad, e-posta veya telefonda arar. Büyük/küçük harf ve Türkçe karakter
    /// duyarsızdır ("ahmet" = "AHMET", "sahin" = "Şahin"). Bkz. <see cref="TextSearch"/>.
    /// Telefon araması yalnızca harf içermeyen terimlerde yapılır ("0555 000 01").
    /// </summary>
    public async Task<IReadOnlyList<Resident>> SearchAsync(string term, CancellationToken ct = default)
    {
        var residents = await GetAllAsync(ct);
        if (string.IsNullOrWhiteSpace(term))
        {
            return residents;
        }

        var normalized = TextSearch.Normalize(term.Trim());
        var digits = term.Any(char.IsLetter) ? string.Empty : TextSearch.DigitsOnly(term);

        return residents
            .Where(r =>
                TextSearch.ContainsAny(normalized, r.FirstName, r.LastName, r.FullName, r.Email)
                || (digits.Length > 0 && r.PhoneNumber.Value.Contains(digits, StringComparison.Ordinal)))
            .ToList();
    }

    public async Task<IReadOnlyList<Resident>> GetByApartmentAsync(int apartmentId, CancellationToken ct = default)
    {
        return await ApplyDefaultOrder(Query().Where(r => r.ApartmentId == apartmentId)).ToListAsync(ct);
    }

    public Task<bool> HasRequestsAsync(int residentId, CancellationToken ct = default)
    {
        return Context.MaintenanceRequests.AnyAsync(r => r.ResidentId == residentId, ct);
    }

    protected override IQueryable<Resident> Query() => Set.Include(r => r.Apartment);

    protected override IQueryable<Resident> ApplyDefaultOrder(IQueryable<Resident> query) =>
        query.OrderBy(r => r.LastName).ThenBy(r => r.FirstName).ThenBy(r => r.Id);
}