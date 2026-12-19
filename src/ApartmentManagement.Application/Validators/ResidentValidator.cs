using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Application.Validators;

/// <summary>Sakin formu kontrolleri. Ad/soyad/e-posta kuralları Domain'deki Person sınıfındadır.</summary>
public static class ResidentValidator
{
    public static void Validate(CreateResidentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        RequireApartment(dto.ApartmentId);
        RequirePhone(dto.PhoneNumber);
    }

    public static void Validate(UpdateResidentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        RequireApartment(dto.ApartmentId);
        RequirePhone(dto.PhoneNumber);
    }

    private static void RequireApartment(int apartmentId)
    {
        if (apartmentId <= 0)
        {
            throw new DomainValidationException("ApartmentId", "Lütfen sakin için bir daire seçiniz.");
        }
    }

    private static void RequirePhone(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new DomainValidationException("PhoneNumber", "Telefon numarası boş olamaz.");
        }
    }
}
