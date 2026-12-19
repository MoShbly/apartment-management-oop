using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.Interfaces;

/// <summary>Soyutlama: arıza/talep işlemlerinin ve yapay zekâ önerisinin sözleşmesi.</summary>
public interface IMaintenanceRequestService
{
    Task<IReadOnlyList<MaintenanceRequestDto>> GetAllAsync(CancellationToken ct = default);

    Task<MaintenanceRequestDto> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>Başlık ve açıklamada arar; boş arama tüm talepleri döndürür.</summary>
    Task<IReadOnlyList<MaintenanceRequestDto>> SearchAsync(string? term, CancellationToken ct = default);

    /// <summary>Kategori/öncelik/durum/metin filtresi; null alanlar uygulanmaz.</summary>
    Task<IReadOnlyList<MaintenanceRequestDto>> FilterAsync(RequestFilterDto filter, CancellationToken ct = default);

    /// <summary>Talebi oluşturur; ApartmentId sakinin dairesinden alınır, durum "Beklemede" başlar.</summary>
    Task<MaintenanceRequestDto> CreateAsync(CreateMaintenanceRequestDto dto, CancellationToken ct = default);

    /// <exception cref="Domain.Exceptions.BusinessRuleException">Talep kapanmışsa (Tamamlandı/İptal).</exception>
    Task<MaintenanceRequestDto> UpdateAsync(int id, UpdateMaintenanceRequestDto dto, CancellationToken ct = default);

    Task DeleteAsync(int id, CancellationToken ct = default);

    /// <exception cref="Domain.Exceptions.InvalidStatusTransitionException">Geçiş kurallara aykırıysa.</exception>
    Task<MaintenanceRequestDto> ChangeStatusAsync(int id, RequestStatus newStatus, CancellationToken ct = default);

    /// <summary>
    /// Açıklamaya göre yapay zekâdan kategori/öncelik önerisi alır. Sonuç yalnızca öneridir;
    /// kullanıcı kabul edebilir veya farklı bir kategori seçebilir (override).
    /// </summary>
    Task<ClassificationResult> SuggestClassificationAsync(string description, CancellationToken ct = default);
}
