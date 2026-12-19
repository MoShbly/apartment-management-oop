namespace ApartmentManagement.Application.DTOs;

/// <summary>Arayüzde gösterilen sakin bilgisi. Telefon okunabilir biçimdedir ("0532 123 45 67").</summary>
public sealed record ResidentDto(
    int Id,
    string FirstName,
    string LastName,
    string FullName,
    string PhoneNumber,
    string? Email,
    int ApartmentId,
    string ApartmentNumber,
    DateTime CreatedAt);

/// <summary>Yeni sakin oluşturma isteği. Telefon metin olarak alınır, serviste PhoneNumber nesnesine çevrilir.</summary>
public sealed record CreateResidentDto(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    int ApartmentId);

/// <summary>Sakin güncelleme isteği. ApartmentId değişirse sakin başka daireye taşınır.</summary>
public sealed record UpdateResidentDto(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    int ApartmentId);
