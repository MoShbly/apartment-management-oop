namespace ApartmentManagement.AI.Models;

/// <summary>Tek bir sınıfın (ör. "Elevator") test kümesindeki başarımı.</summary>
/// <param name="Label">Sınıf adı.</param>
/// <param name="Precision">Kesinlik: bu sınıf dediklerimizin ne kadarı doğru (0..1).</param>
/// <param name="Recall">Duyarlılık: bu sınıfa ait örneklerin ne kadarını bulduk (0..1).</param>
/// <param name="LogLoss">Bu sınıf için log-loss (küçük olması iyidir).</param>
/// <param name="TestCount">Test kümesinde bu sınıftan kaç örnek vardı.</param>
public sealed record ClassMetric(string Label, double Precision, double Recall, double LogLoss, int TestCount);

/// <summary>
/// Bir modelin ayrılmış test kümesindeki değerlendirme sonucu.
/// MicroAccuracy: tüm test örneklerinde doğru tahmin oranı.
/// MacroAccuracy: sınıf başına doğruluğun ortalaması (dengesiz sınıflarda daha adil).
/// LogLoss: olasılık tahminlerinin kalitesi (0'a yakın olması iyidir).
/// </summary>
public sealed record ModelMetrics(
    string ModelName,
    string Algorithm,
    double MicroAccuracy,
    double MacroAccuracy,
    double LogLoss,
    double LogLossReduction,
    IReadOnlyList<ClassMetric> PerClass,
    string ConfusionMatrixText,
    int TrainCount,
    int TestCount);

/// <summary>
/// İki modelin (kategori + öncelik) birlikte eğitildiği bir eğitim çalışmasının raporu.
/// Model dosyalarının yanına JSON olarak kaydedilir; uygulama yeniden açıldığında son metrikler gösterilebilir.
/// </summary>
/// <param name="CategoryMetrics">Kategori modelinin test metrikleri.</param>
/// <param name="PriorityMetrics">Öncelik modelinin test metrikleri.</param>
/// <param name="TotalSamples">Veri setindeki toplam örnek sayısı (son model hepsiyle eğitilir).</param>
/// <param name="DatasetSha256">Veri setinin özeti: veri seti değişirse eski model otomatik yeniden eğitilir.</param>
/// <param name="TrainedAtUtc">Eğitim zamanı (UTC).</param>
/// <param name="TrainingFingerprint">Eğitim ayarlarının özeti (şema sürümü, algoritma, tohum, test oranı):
/// ayarlar veya pipeline değişirse eski model kullanılmaz, yeniden eğitilir.</param>
public sealed record ModelTrainingReport(
    ModelMetrics CategoryMetrics,
    ModelMetrics PriorityMetrics,
    int TotalSamples,
    string DatasetSha256,
    DateTime TrainedAtUtc,
    string? TrainingFingerprint = null);
