using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.DTOs;

/// <summary>
/// DTO (Data Transfer Object): arayüze gönderilen salt-okunur daire verisi.
/// record kullanımı: değişmez (immutable) ve değere göre karşılaştırılan veri taşıyıcı.
/// </summary>
public sealed record ApartmentDto(
    int Id,
    string ApartmentNumber,
    int Floor,
    ApartmentStatus Status,
    string StatusDisplay,
    int ResidentCount,
    DateTime CreatedAt);

/// <summary>Yeni daire oluşturma isteği.</summary>
public sealed record CreateApartmentDto(
    string ApartmentNumber,
    int Floor,
    ApartmentStatus Status = ApartmentStatus.Vacant);

/// <summary>Daire güncelleme isteği (durum da bu formdan değiştirilebilir).</summary>
public sealed record UpdateApartmentDto(
    string ApartmentNumber,
    int Floor,
    ApartmentStatus Status);
