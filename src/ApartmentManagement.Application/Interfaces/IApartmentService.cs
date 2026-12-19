using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.Interfaces;

/// <summary>
/// Soyutlama: daire işlemlerinin sözleşmesi. Arayüz (UI) yalnızca bu interface'i bilir;
/// gerçek sınıf (ApartmentService) bağımlılık enjeksiyonu (DI) ile verilir.
/// Hatalar DomainException türevleri olarak fırlatılır (mesajlar Türkçedir).
/// </summary>
public interface IApartmentService
{
    Task<IReadOnlyList<ApartmentDto>> GetAllAsync(CancellationToken ct = default);

    /// <exception cref="Domain.Exceptions.EntityNotFoundException">Daire yoksa.</exception>
    Task<ApartmentDto> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Daire numarasında arar; boş arama tüm daireleri döndürür.</summary>
    Task<IReadOnlyList<ApartmentDto>> SearchAsync(string? term, CancellationToken ct = default);

    /// <exception cref="Domain.Exceptions.DuplicateEntityException">Aynı numaralı daire varsa.</exception>
    Task<ApartmentDto> CreateAsync(CreateApartmentDto dto, CancellationToken ct = default);

    Task<ApartmentDto> UpdateAsync(int id, UpdateApartmentDto dto, CancellationToken ct = default);

    /// <exception cref="Domain.Exceptions.BusinessRuleException">Dairede sakin veya talep varsa.</exception>
    Task DeleteAsync(int id, CancellationToken ct = default);

    /// <summary>Daire durumunu elle değiştirir (örn. Bakımda). Sakin varken "Boş" yapılamaz.</summary>
    Task<ApartmentDto> ChangeStatusAsync(int id, ApartmentStatus status, CancellationToken ct = default);
}
