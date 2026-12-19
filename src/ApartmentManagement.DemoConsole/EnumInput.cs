using System.Globalization;

using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.DemoConsole;

/// <summary>
/// Komut satırındaki filtre değerlerini enum'a çevirir. İngilizce adı ("Elevator") veya
/// Türkçe görünen adı ("Asansör") kabul eder; büyük/küçük harf duyarsızdır. Sayılar kabul edilmez.
/// </summary>
public static class EnumInput
{
    private static readonly CompareInfo TurkishCompare = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    public static RequestCategory? ParseCategory(string? text) => Parse<RequestCategory>(text, "kategori", c => c.ToDisplayName());

    public static RequestPriority? ParsePriority(string? text) => Parse<RequestPriority>(text, "öncelik", p => p.ToDisplayName());

    public static RequestStatus? ParseStatus(string? text) => Parse<RequestStatus>(text, "durum", s => s.ToDisplayName());

    private static TEnum? Parse<TEnum>(string? text, string fieldName, Func<TEnum, string> displayName)
        where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var trimmed = text.Trim();
        foreach (var value in Enum.GetValues<TEnum>())
        {
            if (string.Equals(value.ToString(), trimmed, StringComparison.OrdinalIgnoreCase)
                || TurkishCompare.Compare(displayName(value), trimmed, CompareOptions.IgnoreCase) == 0)
            {
                return value;
            }
        }

        var allowed = string.Join(", ", Enum.GetValues<TEnum>().Select(v => $"{v} ({displayName(v)})"));
        throw new UsageException($"Geçersiz {fieldName}: '{trimmed}'. Geçerli değerler: {allowed}");
    }
}
