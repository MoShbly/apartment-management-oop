using System.Text;

namespace ApartmentManagement.Domain.Common;

/// <summary>
/// Türkçe dostu, büyük/küçük harf ve Türkçe karakter duyarsız metin arama yardımcıları.
/// Neden bellekte? SQLite'ın LIKE/lower() fonksiyonları yalnızca ASCII harflerde büyük/küçük harf
/// duyarsızdır ("Ş" ile "ş" eşleşmez). Bu projede veri hacmi küçük olduğundan metin araması (Infrastructure depoları ve Application rehber araması),
/// kayıtlar okunduktan sonra burada yapılır; böylece "şahin", "ŞAHİN" ve "sahin" aynı sonucu verir.
/// </summary>
public static class TextSearch
{
    /// <summary>Metni arama için normalleştirir: küçük harf + Türkçe karakterlerin ASCII karşılığı.</summary>
    public static string Normalize(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            builder.Append(c switch
            {
                'ç' or 'Ç' => 'c',
                'ğ' or 'Ğ' => 'g',
                'ı' or 'I' or 'İ' or 'i' => 'i',
                'ö' or 'Ö' => 'o',
                'ş' or 'Ş' => 's',
                'ü' or 'Ü' => 'u',
                _ => char.ToLowerInvariant(c)
            });
        }

        return builder.ToString();
    }

    /// <summary>Aranan terim, verilen alanlardan herhangi birinde geçiyor mu?</summary>
    public static bool ContainsAny(string normalizedTerm, params string?[] fields)
    {
        foreach (var field in fields)
        {
            if (Normalize(field).Contains(normalizedTerm, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Terimdeki rakamları döner (telefon araması için, örn. "0555 000" → "0555000").</summary>
    public static string DigitsOnly(string text)
    {
        return new string(text.Where(char.IsAsciiDigit).ToArray());
    }
}