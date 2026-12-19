using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.DTOs;

/// <summary>Yapay zekâ sınıflandırma sonucu (öneri). Güven değerleri 0..1 aralığındadır.</summary>
/// <param name="PredictedCategory">Tahmin edilen kategori.</param>
/// <param name="CategoryConfidence">Kategori tahmininin güven değeri (0..1).</param>
/// <param name="SuggestedPriority">Önerilen öncelik.</param>
/// <param name="PriorityConfidence">Öncelik tahmininin güven değeri (0..1).</param>
/// <param name="Explanation">Kullanıcıya gösterilecek Türkçe açıklama.</param>
/// <param name="CategoryScores">Her kategori için olasılık skoru.</param>
/// <param name="IsLowConfidence">Güven düşükse true; kullanıcının kontrol etmesi önerilir.</param>
public sealed record ClassificationResult(
    RequestCategory PredictedCategory,
    float CategoryConfidence,
    RequestPriority SuggestedPriority,
    float PriorityConfidence,
    string Explanation,
    IReadOnlyDictionary<RequestCategory, float> CategoryScores,
    bool IsLowConfidence);
