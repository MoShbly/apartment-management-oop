using ApartmentManagement.Domain.Entities;

namespace ApartmentManagement.Domain.Interfaces;

/// <summary>Daireye özgü sorgular.</summary>
public interface IApartmentRepository : IRepository<Apartment>
{
    /// <summary>Aynı numaralı daire var mı? Güncellemede <paramref name="excludeId"/> kendisini hariç tutar.</summary>
    Task<bool> ExistsByNumberAsync(string apartmentNumber, int? excludeId = null, CancellationToken ct = default);

    Task<IReadOnlyList<Apartment>> SearchByNumberAsync(string term, CancellationToken ct = default);

    Task<bool> HasResidentsAsync(int apartmentId, CancellationToken ct = default);

    Task<bool> HasRequestsAsync(int apartmentId, CancellationToken ct = default);
}
