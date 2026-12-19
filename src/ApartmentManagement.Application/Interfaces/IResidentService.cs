using ApartmentManagement.Application.DTOs;

namespace ApartmentManagement.Application.Interfaces;

/// <summary>
/// Soyutlama: sakin işlemlerinin sözleşmesi. Sakin eklenince/taşınınca/silinince
/// dairenin durumu (Boş/Dolu) otomatik güncellenir.
/// </summary>
public interface IResidentService
{
    Task<IReadOnlyList<ResidentDto>> GetAllAsync(CancellationToken ct = default);

    Task<ResidentDto> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Ad, soyad, telefon veya e-postada arar; boş arama tüm sakinleri döndürür.</summary>
    Task<IReadOnlyList<ResidentDto>> SearchAsync(string? term, CancellationToken ct = default);

    Task<IReadOnlyList<ResidentDto>> GetByApartmentAsync(int apartmentId, CancellationToken ct = default);

    Task<ResidentDto> CreateAsync(CreateResidentDto dto, CancellationToken ct = default);

    Task<ResidentDto> UpdateAsync(int id, UpdateResidentDto dto, CancellationToken ct = default);

    /// <exception cref="Domain.Exceptions.BusinessRuleException">Sakine ait talep varsa.</exception>
    Task DeleteAsync(int id, CancellationToken ct = default);
}
