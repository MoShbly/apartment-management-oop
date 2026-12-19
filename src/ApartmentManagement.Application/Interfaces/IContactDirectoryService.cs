using ApartmentManagement.Application.DTOs;

namespace ApartmentManagement.Application.Interfaces;

/// <summary>
/// İletişim rehberi: sakinler ve bina yöneticileri tek bir List&lt;Person&gt; içinde tutulur
/// ve her biri için GetRoleDescription() çağrılır (polimorfizm gösterimi).
/// </summary>
public interface IContactDirectoryService
{
    Task<IReadOnlyList<PersonDto>> GetAllContactsAsync(CancellationToken ct = default);

    /// <summary>Ad, telefon veya e-postada arar; boş arama tüm kişileri döndürür.</summary>
    Task<IReadOnlyList<PersonDto>> SearchAsync(string? term, CancellationToken ct = default);
}
