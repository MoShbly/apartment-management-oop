using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Application.Validators;

/// <summary>Talep formu kontrolleri. Başlık/açıklama uzunlukları Domain'deki MaintenanceRequest sınıfındadır.</summary>
public static class MaintenanceRequestValidator
{
    /// <summary>Yapay zekâ önerisi için gereken en kısa açıklama uzunluğu.</summary>
    public const int MinDescriptionLengthForSuggestion = 5;

    public static void Validate(CreateMaintenanceRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.ResidentId <= 0)
        {
            throw new DomainValidationException("ResidentId", "Lütfen talebi bildiren sakini seçiniz.");
        }
    }

    public static void Validate(UpdateMaintenanceRequestDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
    }

    /// <summary>Açıklamayı kırpar; boş veya çok kısaysa hata fırlatır.</summary>
    public static string ValidateDescriptionForSuggestion(string? description)
    {
        var text = description?.Trim() ?? string.Empty;
        if (text.Length < MinDescriptionLengthForSuggestion)
        {
            throw new DomainValidationException(
                "Description",
                $"Yapay zekâ önerisi için en az {MinDescriptionLengthForSuggestion} karakterlik bir açıklama giriniz.");
        }

        return text;
    }
}
