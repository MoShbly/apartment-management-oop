using System.Text.RegularExpressions;

using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Domain.Common;

/// <summary>
/// Tekrarlanan doğrulama kodunu tek yerde toplayan yardımcı sınıf (DRY).
/// Kural ihlalinde Türkçe mesajlı <see cref="DomainValidationException"/> fırlatır.
/// </summary>
internal static partial class Guard
{
    /// <summary>Metni kırpar; boşsa veya uzunluk sınırı dışındaysa hata fırlatır.</summary>
    public static string RequiredText(string? value, string fieldName, string displayName, int minLength, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainValidationException(fieldName, $"{displayName} boş olamaz.");
        }

        var trimmed = value.Trim();
        if (trimmed.Length < minLength || trimmed.Length > maxLength)
        {
            throw new DomainValidationException(
                fieldName,
                $"{displayName} {minLength} ile {maxLength} karakter arasında olmalıdır.");
        }

        return trimmed;
    }

    /// <summary>İsteğe bağlı metin: boşsa null döner, doluysa kırpılıp uzunluğu kontrol edilir.</summary>
    public static string? OptionalText(string? value, string fieldName, string displayName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainValidationException(fieldName, $"{displayName} en fazla {maxLength} karakter olabilir.");
        }

        return trimmed;
    }

    /// <summary>İsteğe bağlı e-posta: boşsa null, doluysa basit biçim kontrolü yapılır.</summary>
    public static string? OptionalEmail(string? value, string fieldName)
    {
        var email = OptionalText(value, fieldName, "E-posta adresi", 100);
        if (email is not null && !EmailRegex().IsMatch(email))
        {
            throw new DomainValidationException(fieldName, "Geçerli bir e-posta adresi giriniz.");
        }

        return email;
    }

    public static int InRange(int value, int min, int max, string fieldName, string displayName)
    {
        if (value < min || value > max)
        {
            throw new DomainValidationException(fieldName, $"{displayName} {min} ile {max} arasında olmalıdır.");
        }

        return value;
    }

    /// <summary>Yabancı anahtar (Id) pozitif olmalıdır.</summary>
    public static int ValidId(int id, string fieldName, string displayName)
    {
        if (id <= 0)
        {
            throw new DomainValidationException(fieldName, $"Geçerli bir {displayName} seçilmelidir.");
        }

        return id;
    }

    /// <summary>Enum değeri tanımlı olmalıdır (örn. (RequestStatus)99 reddedilir).</summary>
    public static TEnum DefinedEnum<TEnum>(TEnum value, string fieldName, string displayName)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(value))
        {
            throw new DomainValidationException(fieldName, $"Geçersiz {displayName} değeri.");
        }

        return value;
    }

    public static T NotNull<T>(T? value, string fieldName, string displayName)
        where T : class
    {
        return value ?? throw new DomainValidationException(fieldName, $"{displayName} boş olamaz.");
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}
