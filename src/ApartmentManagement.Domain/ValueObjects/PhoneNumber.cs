using System.Diagnostics.CodeAnalysis;
using System.Text;

using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Domain.ValueObjects;

/// <summary>
/// Değer nesnesi (Value Object): değişmez (immutable) Türkiye telefon numarası.
/// Kapsülleme: yapıcı private; nesne yalnızca <see cref="Create"/> ile, doğrulanarak oluşturulur.
/// Eşitlik kimliğe göre değil değere göre yapılır (Equals/GetHashCode override).
/// </summary>
public sealed class PhoneNumber : IEquatable<PhoneNumber>
{
    private const string InvalidMessage =
        "Geçerli bir telefon numarası giriniz (örn. 0532 123 45 67).";

    private PhoneNumber(string value)
    {
        Value = value;
    }

    /// <summary>Normalleştirilmiş değer: 0 ile başlayan 11 hane, örn. "05321234567".</summary>
    public string Value { get; }

    /// <summary>
    /// Kullanıcı girdisini doğrular ve normalleştirir. Kabul edilen örnekler:
    /// "0532 123 45 67", "+90 (532) 123-45-67", "905321234567", "5321234567", "0212 555 66 77".
    /// </summary>
    /// <exception cref="DomainValidationException">Numara geçersizse.</exception>
    public static PhoneNumber Create(string? input)
    {
        return TryNormalize(input, out var normalized)
            ? new PhoneNumber(normalized)
            : throw new DomainValidationException(nameof(PhoneNumber), InvalidMessage);
    }

    /// <summary>Hata fırlatmadan dener; arayüzde anlık doğrulama için kullanışlıdır.</summary>
    public static bool TryCreate(string? input, [NotNullWhen(true)] out PhoneNumber? phoneNumber)
    {
        phoneNumber = TryNormalize(input, out var normalized) ? new PhoneNumber(normalized) : null;
        return phoneNumber is not null;
    }

    /// <summary>Okunabilir biçim: "0532 123 45 67".</summary>
    public string FormatForDisplay() =>
        $"{Value[..4]} {Value[4..7]} {Value[7..9]} {Value[9..]}";

    public override string ToString() => Value;

    public bool Equals(PhoneNumber? other) => other is not null && Value == other.Value;

    public override bool Equals(object? obj) => obj is PhoneNumber other && Equals(other);

    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    public static bool operator ==(PhoneNumber? left, PhoneNumber? right) => Equals(left, right);

    public static bool operator !=(PhoneNumber? left, PhoneNumber? right) => !Equals(left, right);

    private static bool TryNormalize(string? input, out string normalized)
    {
        normalized = string.Empty;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        var text = input.Trim();
        if (text.StartsWith('+'))
        {
            text = text[1..];
        }

        // Boşluk, tire, nokta ve parantezler ayırıcıdır; bunların dışında yalnızca rakam kabul edilir.
        var digits = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (char.IsAsciiDigit(c))
            {
                digits.Append(c);
            }
            else if (c is not (' ' or '-' or '(' or ')' or '.'))
            {
                return false;
            }
        }

        var raw = digits.ToString();
        var national = raw.Length switch
        {
            14 when raw.StartsWith("0090", StringComparison.Ordinal) => "0" + raw[4..],
            12 when raw.StartsWith("90", StringComparison.Ordinal) => "0" + raw[2..],
            11 when raw[0] == '0' => raw,
            10 when raw[0] != '0' => "0" + raw,
            _ => null
        };

        // Türkiye: sabit hat 02x/03x/04x, mobil 05x, kurumsal 0850 gibi 08x.
        if (national is null || national[1] is not ('2' or '3' or '4' or '5' or '8'))
        {
            return false;
        }

        normalized = national;
        return true;
    }
}
