using Microsoft.ML.Data;

namespace ApartmentManagement.AI.Models;

/// <summary>
/// ML.NET modelinin ÇIKIŞ şeması için ortak (abstract) temel sınıf — Kalıtım örneği.
/// <see cref="PredictedLabel"/>: en yüksek olasılıklı etiket; <see cref="Score"/>: her etiketin olasılığı.
/// Score dizisinin sırası modelin etiket sırasıdır; bu sıra "slot names" ile okunur, varsayılmaz.
/// </summary>
public abstract class LabelPrediction
{
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    [ColumnName("Score")]
    public float[] Score { get; set; } = [];
}

/// <summary>Kategori modelinin çıktısı (Elevator, Electrical, ...).</summary>
public sealed class CategoryPrediction : LabelPrediction
{
}

/// <summary>Öncelik modelinin çıktısı (Low, Medium, High).</summary>
public sealed class PriorityPrediction : LabelPrediction
{
}
