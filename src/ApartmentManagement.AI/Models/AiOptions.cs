namespace ApartmentManagement.AI.Models;

/// <summary>Hangi ML.NET çok sınıflı (multiclass) eğitim algoritmasının kullanılacağı.</summary>
public enum TrainerAlgorithm
{
    /// <summary>SDCA (Stochastic Dual Coordinate Ascent) ile maksimum entropi (çok sınıflı lojistik regresyon).</summary>
    SdcaMaximumEntropy = 0,

    /// <summary>L-BFGS optimizasyonu ile maksimum entropi (çok sınıflı lojistik regresyon).</summary>
    LbfgsMaximumEntropy = 1
}

/// <summary>
/// Yapay zekâ modülünün ayarları. DI ile tek bir örnek (singleton) olarak paylaşılır.
/// Varsayılanlar öğrenci bilgisayarında ek ayar gerektirmeden çalışacak şekilde seçilmiştir.
/// </summary>
public sealed class AiOptions
{
    /// <summary>Eğitilmiş model dosyalarının (.zip) ve eğitim raporunun saklandığı klasör.</summary>
    public string ModelDirectory { get; set; } = GetDefaultModelDirectory();

    /// <summary>Kategori güveni bu değerin altındaysa sonuç "düşük güven" olarak işaretlenir (0..1).</summary>
    public float LowConfidenceThreshold { get; set; } = 0.5f;

    /// <summary>Rastgelelik tohumu: aynı veriyle her eğitim aynı sonucu versin (tekrarlanabilirlik).</summary>
    public int Seed { get; set; } = 42;

    /// <summary>Veri setinin test (değerlendirme) için ayrılan oranı. 0.2 = %20 test, %80 eğitim.</summary>
    public double TestFraction { get; set; } = 0.2;

    /// <summary>
    /// İsteğe bağlı harici CSV dosyası. <c>null</c> ise DLL içine gömülü veri seti kullanılır (önerilen).
    /// </summary>
    public string? DatasetPath { get; set; }

    /// <summary>
    /// Eğitim algoritması. Varsayılan SDCA: bu veri setinde ayrılmış test kümesinde
    /// LBFGS ile karşılaştırılarak seçildi (bkz. ModelTrainer açıklaması).
    /// </summary>
    public TrainerAlgorithm Algorithm { get; set; } = TrainerAlgorithm.SdcaMaximumEntropy;

    /// <summary>Varsayılan model klasörü: %LOCALAPPDATA%/ApartmentManagement/MLModels (Linux: ~/.local/share/...).</summary>
    public static string GetDefaultModelDirectory() =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ApartmentManagement",
            "MLModels");

    /// <summary>Ayarların geçerli olup olmadığını kontrol eder; hatalı ayar erken ve açık bir mesajla bildirilir.</summary>
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(ModelDirectory))
        {
            throw new ArgumentException("Model klasörü boş olamaz.", nameof(ModelDirectory));
        }

        if (LowConfidenceThreshold is < 0f or > 1f)
        {
            throw new ArgumentOutOfRangeException(nameof(LowConfidenceThreshold), "Güven eşiği 0 ile 1 arasında olmalıdır.");
        }

        if (TestFraction is <= 0d or >= 1d)
        {
            throw new ArgumentOutOfRangeException(nameof(TestFraction), "Test oranı 0 ile 1 arasında (hariç) olmalıdır.");
        }
    }
}
