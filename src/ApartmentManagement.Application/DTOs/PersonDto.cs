namespace ApartmentManagement.Application.DTOs;

/// <summary>
/// İletişim rehberi satırı. <see cref="Role"/> değeri Person.GetRoleDescription() çağrısından gelir:
/// aynı metot sakin için "Daire Sakini", yönetici için "Bina Yöneticisi" döndürür (polimorfizm).
/// </summary>
public sealed record PersonDto(
    int Id,
    string FullName,
    string Role,
    string Phone,
    string? Email,
    string? ApartmentNumber);
