using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Application.Validators;

/// <summary>
/// DTO düzeyinde girdi kontrolü. Ayrıntılı kurallar (uzunluk, karakterler, kat aralığı)
/// Domain'deki Apartment sınıfında olduğu için burada tekrar yazılmaz.
/// </summary>
public static class ApartmentValidator
{
    public static void Validate(CreateApartmentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        RequireNumber(dto.ApartmentNumber);
    }

    public static void Validate(UpdateApartmentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        RequireNumber(dto.ApartmentNumber);
    }

    /// <summary>Tekrar kontrolü için numarayı Domain ile aynı biçime getirir (" a-3 " → "A-3").</summary>
    public static string NormalizeNumber(string apartmentNumber) => apartmentNumber.Trim().ToUpperInvariant();

    private static void RequireNumber(string? apartmentNumber)
    {
        if (string.IsNullOrWhiteSpace(apartmentNumber))
        {
            throw new DomainValidationException("ApartmentNumber", "Daire numarası boş olamaz.");
        }
    }
}
