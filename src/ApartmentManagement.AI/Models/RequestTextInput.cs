namespace ApartmentManagement.AI.Models;

/// <summary>
/// ML.NET modelinin GİRİŞ şeması. Her özellik bir veri sütununa karşılık gelir.
/// <see cref="Label"/> eğitimde doğru cevabı (kategori veya öncelik adı) taşır; tahminde boş bırakılır.
/// </summary>
public sealed class RequestTextInput
{
    /// <summary>Ön işlemden geçirilmiş (küçük harf, noktalama temizlenmiş) arıza açıklaması.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Etiket: kategori modeli için "Elevator" vb., öncelik modeli için "High" vb.</summary>
    public string Label { get; set; } = string.Empty;
}
