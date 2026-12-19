using System.Text;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.AI.Classification;

/// <summary>
/// Model tahmininden kullanıcıya gösterilecek Türkçe açıklamayı üretir.
/// Not: Bu sınıf tahmin YAPMAZ; yalnızca modelin verdiği kategori/öncelik/güven değerlerini
/// sabit cümle şablonlarıyla okunur bir metne çevirir.
/// </summary>
public static class ExplanationBuilder
{
    /// <summary>Düşük güven uyarısının başlangıcı (testler ve arayüz bu ifadeyi arayabilir).</summary>
    public const string LowConfidencePrefix = "Model bu tahminden emin değil";

    /// <summary>Kategori başına öneri cümlesi.</summary>
    public static string GetCategorySentence(RequestCategory category) => category switch
    {
        RequestCategory.Elevator =>
            "Asansör arızası tespit edildi. Teknik servis tarafından kontrol edilmesi önerilir.",
        RequestCategory.Electrical =>
            "Elektrik arızası tespit edildi. Yetkili bir elektrikçi tarafından kontrol edilmesi önerilir.",
        RequestCategory.Plumbing =>
            "Su/tesisat arızası tespit edildi. Tesisatçı tarafından kontrol edilmesi önerilir; gaz kokusu varsa gaz vanası kapatılmalı ve 187 aranmalıdır.",
        RequestCategory.Cleaning =>
            "Temizlik talebi tespit edildi. Temizlik görevlisine iletilmesi önerilir.",
        RequestCategory.Security =>
            "Güvenlik sorunu tespit edildi. Bina yönetiminin ve güvenlik görevlisinin bilgilendirilmesi önerilir.",
        _ =>
            "Talep 'Diğer' kategorisinde değerlendirildi. Bina yönetimi tarafından incelenmesi önerilir."
    };

    /// <summary>Öncelik başına cümle.</summary>
    public static string GetPrioritySentence(RequestPriority priority) => priority switch
    {
        RequestPriority.High =>
            "Önerilen öncelik: Yüksek — can/mal güvenliğini veya binanın kullanımını ciddi etkileyebilir, en kısa sürede ilgilenilmelidir.",
        RequestPriority.Medium =>
            "Önerilen öncelik: Orta — birkaç gün içinde çözülmesi önerilir.",
        _ =>
            "Önerilen öncelik: Düşük — planlı bakım sırasında ele alınabilir."
    };

    /// <summary>Tüm açıklamayı oluşturur.</summary>
    /// <param name="category">Tahmin edilen kategori.</param>
    /// <param name="categoryConfidence">Kategori güveni (0..1).</param>
    /// <param name="priority">Önerilen öncelik.</param>
    /// <param name="priorityConfidence">Öncelik güveni (0..1).</param>
    /// <param name="lowConfidenceThreshold">Bu değerin altındaki güvenlerde uyarı eklenir.</param>
    public static string Build(
        RequestCategory category,
        float categoryConfidence,
        RequestPriority priority,
        float priorityConfidence,
        float lowConfidenceThreshold)
    {
        var sb = new StringBuilder();
        sb.Append(GetCategorySentence(category));
        sb.Append(' ').Append(GetPrioritySentence(priority));
        sb.Append(" (Kategori güveni: ").Append(FormatPercent(categoryConfidence))
          .Append(", öncelik güveni: ").Append(FormatPercent(priorityConfidence)).Append(".)");

        if (categoryConfidence < lowConfidenceThreshold)
        {
            sb.Append(' ').Append(LowConfidencePrefix).Append(" (").Append(FormatPercent(categoryConfidence))
              .Append("). Lütfen kategoriyi kontrol edin.");
        }

        if (priorityConfidence < lowConfidenceThreshold)
        {
            sb.Append(" Öncelik önerisi de kesin değil (").Append(FormatPercent(priorityConfidence))
              .Append("); lütfen önceliği kontrol edin.");
        }

        sb.Append(" Bu yalnızca bir makine öğrenmesi önerisidir; kategori ve önceliği değiştirebilirsiniz.");
        return sb.ToString();
    }

    /// <summary>0..1 değerini Türkçe yüzde biçimine çevirir: 0.873 → "%87".</summary>
    public static string FormatPercent(float value)
    {
        int percent = (int)Math.Round(Math.Clamp(value, 0f, 1f) * 100, MidpointRounding.AwayFromZero);
        return "%" + percent.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
