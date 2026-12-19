using ApartmentManagement.AI.Models;

namespace ApartmentManagement.AI.Training;

/// <summary>
/// Modeli yeniden eğitme ve son eğitim metriklerini okuma sözleşmesi (DemoConsole "train" komutu bunu kullanır).
/// Sınıflandırma (<c>IRequestClassificationService</c>) ile eğitimi ayrı arayüzlere bölmek
/// Arayüz Ayrımı İlkesi'nin (Interface Segregation) bir örneğidir: formlar yalnızca sınıflandırmayı görür.
/// </summary>
public interface IModelTrainingService
{
    /// <summary>Kategori ve öncelik modellerini veri setinden yeniden eğitir, diske kaydeder ve raporu döndürür.</summary>
    Task<ModelTrainingReport> RetrainAsync(CancellationToken ct = default);

    /// <summary>
    /// Kullanılan modellerin son eğitim raporunu döndürür. Modeller henüz yüklenmediyse önce yüklenir
    /// (dosya yoksa eğitilir).
    /// </summary>
    Task<ModelTrainingReport> GetLastTrainingReportAsync(CancellationToken ct = default);
}
