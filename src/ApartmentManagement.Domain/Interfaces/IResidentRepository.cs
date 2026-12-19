using ApartmentManagement.Domain.Entities;

namespace ApartmentManagement.Domain.Interfaces;

/// <summary>Sakine özgü sorgular. Liste dönen sorgular Apartment navigasyonunu da yükler.</summary>
public interface IResidentRepository : IRepository<Resident>
{
    /// <summary>Ad, soyad, telefon veya e-postada arama yapar.</summary>
    Task<IReadOnlyList<Resident>> SearchAsync(string term, CancellationToken ct = default);

    Task<IReadOnlyList<Resident>> GetByApartmentAsync(int apartmentId, CancellationToken ct = default);

    Task<bool> HasRequestsAsync(int residentId, CancellationToken ct = default);
}
