using System.Globalization;
using System.Text.Json;
using ApartmentManagement.AI.Models;
using ApartmentManagement.AI.Training;
using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ApartmentManagement.AI.Classification;

/// <summary>Modellerin nereden geldiği (demo ve testlerde gösterilir).</summary>
public enum ModelLoadSource
{
    /// <summary>Henüz hiçbir model yüklenmedi.</summary>
    NotLoaded = 0,

    /// <summary>Daha önce kaydedilmiş .zip dosyalarından yüklendi (yeniden eğitim yapılmadı).</summary>
    LoadedFromDisk = 1,

    /// <summary>Dosya yoktu/eskiydi; gömülü veri setinden eğitilip kaydedildi.</summary>
    TrainedFromDataset = 2
}

/// <summary>
/// <see cref="IRequestClassificationService"/> arayüzünün ML.NET ile yazılmış gerçek uygulaması
/// (Soyutlama + Polimorfizm: Application katmanı yalnızca arayüzü bilir).
///
/// Çalışma şekli:
/// - İlk çağrıda modeller tembel (lazy) ve iş parçacığı güvenli (SemaphoreSlim) olarak yüklenir:
///   model dosyaları varsa ve veri setiyle uyumluysa diskten okunur, yoksa gömülü veri setinden eğitilip kaydedilir.
/// - Tamamen yerel ve çevrimdışıdır: internet, API anahtarı veya ücretli servis kullanılmaz.
/// - ML.NET <c>PredictionEngine</c> iş parçacığı güvenli DEĞİLDİR; bu yüzden tahminler bir kilit (lock) ile korunur.
/// </summary>
public sealed class MlNetRequestClassificationService : IRequestClassificationService, IModelTrainingService, IDisposable
{
    /// <summary>Kategori modeli dosya adı.</summary>
    public const string CategoryModelFileName = "category_model.zip";

    /// <summary>Öncelik modeli dosya adı.</summary>
    public const string PriorityModelFileName = "priority_model.zip";

    /// <summary>Eğitim raporu (metrikler + veri seti özeti) dosya adı.</summary>
    public const string ReportFileName = "training_report.json";

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly AiOptions _options;
    private readonly MLContext _mlContext;
    private readonly ModelTrainer _trainer;
    private readonly SemaphoreSlim _loadLock = new(1, 1);
    private volatile LoadedModels? _models;
    private bool _disposed;

    public MlNetRequestClassificationService(AiOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();
        _options = options;
        _mlContext = new MLContext(seed: options.Seed);
        _trainer = new ModelTrainer(_mlContext, options);
    }

    /// <summary>Modellerin en son nereden yüklendiği.</summary>
    public ModelLoadSource LoadSource { get; private set; } = ModelLoadSource.NotLoaded;

    /// <summary>Kullanılan ayarlar (salt okunur erişim için).</summary>
    public AiOptions Options => _options;

    /// <inheritdoc />
    public async Task<ClassificationResult> ClassifyAsync(string description, CancellationToken ct = default)
    {
        string normalized = ValidateAndNormalize(description);
        ct.ThrowIfCancellationRequested();

        LoadedModels models = await EnsureModelsAsync(ct).ConfigureAwait(false);
        (CategoryPrediction categoryPrediction, PriorityPrediction priorityPrediction) = models.Predict(normalized);

        // Skorlar modelin etiket sırasına göre gelir; sıra "slot names" ile eşlenir (varsayılmaz).
        Dictionary<RequestCategory, float> categoryScores =
            MapScores<RequestCategory>(models.CategorySlotNames, categoryPrediction.Score);
        Dictionary<RequestPriority, float> priorityScores =
            MapScores<RequestPriority>(models.PrioritySlotNames, priorityPrediction.Score);

        RequestCategory category = Enum.Parse<RequestCategory>(categoryPrediction.PredictedLabel);
        RequestPriority priority = Enum.Parse<RequestPriority>(priorityPrediction.PredictedLabel);
        float categoryConfidence = categoryScores.Values.Max();
        float priorityConfidence = priorityScores.Values.Max();
        bool isLowConfidence = categoryConfidence < _options.LowConfidenceThreshold;

        string explanation = ExplanationBuilder.Build(
            category, categoryConfidence, priority, priorityConfidence, _options.LowConfidenceThreshold);

        return new ClassificationResult(
            category,
            categoryConfidence,
            priority,
            priorityConfidence,
            explanation,
            categoryScores,
            isLowConfidence);
    }

    /// <inheritdoc />
    public async Task<ModelTrainingReport> RetrainAsync(CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await _loadLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            LoadedModels trained = await Task.Run(TrainAndSave, ct).ConfigureAwait(false);
            _models = trained; // atomik değişim: devam eden tahminler eski modelle tamamlanır
            LoadSource = ModelLoadSource.TrainedFromDataset;
            return trained.Report;
        }
        finally
        {
            _loadLock.Release();
        }
    }

    /// <inheritdoc />
    public async Task<ModelTrainingReport> GetLastTrainingReportAsync(CancellationToken ct = default)
    {
        LoadedModels models = await EnsureModelsAsync(ct).ConfigureAwait(false);
        return models.Report;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _models?.Dispose();
        _loadLock.Dispose();
    }

    private static string ValidateAndNormalize(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainValidationException(
                "Description", "Arıza açıklaması boş olamaz. Lütfen sorunu kısaca yazın.");
        }

        string normalized = TextPreprocessor.Normalize(description);
        if (normalized.Length == 0)
        {
            throw new DomainValidationException(
                "Description", "Arıza açıklaması en az bir harf veya rakam içermelidir.");
        }

        return normalized;
    }

    /// <summary>Çift kontrollü kilitleme (double-checked locking) ile modelleri bir kez yükler.</summary>
    private async Task<LoadedModels> EnsureModelsAsync(CancellationToken ct)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        LoadedModels? current = _models;
        if (current is not null)
        {
            return current;
        }

        await _loadLock.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (_models is null)
            {
                // Eğitim CPU yoğun bir iştir; arayüz (UI) iş parçacığını bloklamamak için arka planda çalışır.
                _models = await Task.Run(LoadOrTrain, ct).ConfigureAwait(false);
            }

            return _models;
        }
        finally
        {
            _loadLock.Release();
        }
    }

    /// <summary>Pipeline (özellik çıkarımı/eğitmen) kodu değiştiğinde artırılır; eski model dosyaları geçersiz sayılır.</summary>
    private const int ModelSchemaVersion = 1;

    private string TrainingFingerprint =>
        string.Create(CultureInfo.InvariantCulture,
            $"v{ModelSchemaVersion}|{_options.Algorithm}|{_options.Seed}|{_options.TestFraction}");

    private LoadedModels LoadOrTrain()
    {
        string datasetHash = DatasetLoader.ComputeSha256(DatasetLoader.ReadText(_options));
        LoadedModels? fromDisk = TryLoadFromDisk(datasetHash);
        if (fromDisk is not null)
        {
            LoadSource = ModelLoadSource.LoadedFromDisk;
            return fromDisk;
        }

        LoadedModels trained = TrainAndSave();
        LoadSource = ModelLoadSource.TrainedFromDataset;
        return trained;
    }

    private LoadedModels? TryLoadFromDisk(string expectedDatasetHash)
    {
        string categoryPath = Path.Combine(_options.ModelDirectory, CategoryModelFileName);
        string priorityPath = Path.Combine(_options.ModelDirectory, PriorityModelFileName);
        string reportPath = Path.Combine(_options.ModelDirectory, ReportFileName);

        if (!File.Exists(categoryPath) || !File.Exists(priorityPath) || !File.Exists(reportPath))
        {
            return null;
        }

        try
        {
            ModelTrainingReport? report =
                JsonSerializer.Deserialize<ModelTrainingReport>(File.ReadAllText(reportPath), JsonOptions);

            // Veri seti değiştiyse eski model kullanılmaz → yeniden eğitilir.
            // Ayarlar/pipeline değiştiyse de (parmak izi farklı) eski model kullanılmaz.
            if (report is null
                || report.DatasetSha256 != expectedDatasetHash
                || report.TrainingFingerprint != TrainingFingerprint)
            {
                return null;
            }

            return new LoadedModels(_mlContext, _trainer.Load(categoryPath), _trainer.Load(priorityPath), report);
        }
        catch (Exception ex) when (ex is IOException or JsonException or InvalidOperationException
                                       or InvalidDataException or FormatException or ArgumentException
                                       or UnauthorizedAccessException or NotSupportedException)
        {
            // Bozuk veya uyumsuz model dosyası: güvenli yol, veri setinden yeniden eğitmektir.
            return null;
        }
    }

    private LoadedModels TrainAndSave()
    {
        string datasetText = DatasetLoader.ReadText(_options);
        IReadOnlyList<LabeledRequest> samples = DatasetLoader.Parse(datasetText);

        TrainedModel category = _trainer.TrainCategoryModel(samples);
        TrainedModel priority = _trainer.TrainPriorityModel(samples);

        var report = new ModelTrainingReport(
            category.Metrics,
            priority.Metrics,
            samples.Count,
            DatasetLoader.ComputeSha256(datasetText),
            DateTime.UtcNow,
            TrainingFingerprint);

        Directory.CreateDirectory(_options.ModelDirectory);
        _trainer.Save(category, Path.Combine(_options.ModelDirectory, CategoryModelFileName));
        _trainer.Save(priority, Path.Combine(_options.ModelDirectory, PriorityModelFileName));

        // Rapor en son yazılır: rapor varsa iki model dosyası da eksiksiz yazılmış demektir.
        string reportPath = Path.Combine(_options.ModelDirectory, ReportFileName);
        // Süreçe özgü geçici dosya: Desktop ve DemoConsole aynı anda eğitse bile birbirinin dosyasını ezmez.
        string tempReportPath = $"{reportPath}.{Environment.ProcessId}.{Guid.NewGuid():N}.tmp";
        File.WriteAllText(tempReportPath, JsonSerializer.Serialize(report, JsonOptions));
        File.Move(tempReportPath, reportPath, overwrite: true);

        return new LoadedModels(_mlContext, category.Transformer, priority.Transformer, report);
    }

    /// <summary>
    /// Skor dizisini enum anahtarlı sözlüğe çevirir. Dizideki i. skor, i. slot adına (etikete) aittir.
    /// Modelde bulunmayan bir enum değeri olursa skoru 0 kabul edilir; böylece sözlük tüm değerleri kapsar.
    /// </summary>
    private static Dictionary<TEnum, float> MapScores<TEnum>(IReadOnlyList<string> slotNames, float[] scores)
        where TEnum : struct, Enum
    {
        if (slotNames.Count != scores.Length)
        {
            throw new InvalidOperationException(
                $"Model çıktısı tutarsız: {slotNames.Count} etiket adı, {scores.Length} skor.");
        }

        Dictionary<TEnum, float> result = Enum.GetValues<TEnum>().ToDictionary(v => v, _ => 0f);
        for (int i = 0; i < scores.Length; i++)
        {
            result[Enum.Parse<TEnum>(slotNames[i])] = scores[i];
        }

        return result;
    }

    /// <summary>
    /// Yüklenmiş iki model + tahmin motorları. Tahmin motorları iş parçacığı güvenli olmadığından
    /// her tahmin <see cref="_sync"/> kilidi altında yapılır.
    /// </summary>
    private sealed class LoadedModels : IDisposable
    {
        private readonly object _sync = new();
        private readonly PredictionEngine<RequestTextInput, CategoryPrediction> _categoryEngine;
        private readonly PredictionEngine<RequestTextInput, PriorityPrediction> _priorityEngine;

        public LoadedModels(MLContext mlContext, ITransformer categoryModel, ITransformer priorityModel, ModelTrainingReport report)
        {
            _categoryEngine = mlContext.Model.CreatePredictionEngine<RequestTextInput, CategoryPrediction>(categoryModel);
            _priorityEngine = mlContext.Model.CreatePredictionEngine<RequestTextInput, PriorityPrediction>(priorityModel);
            CategorySlotNames = ReadScoreSlotNames(_categoryEngine.OutputSchema);
            PrioritySlotNames = ReadScoreSlotNames(_priorityEngine.OutputSchema);
            Report = report;
        }

        public IReadOnlyList<string> CategorySlotNames { get; }

        public IReadOnlyList<string> PrioritySlotNames { get; }

        public ModelTrainingReport Report { get; }

        public (CategoryPrediction Category, PriorityPrediction Priority) Predict(string normalizedDescription)
        {
            var input = new RequestTextInput { Description = normalizedDescription };
            lock (_sync)
            {
                return (_categoryEngine.Predict(input), _priorityEngine.Predict(input));
            }
        }

        public void Dispose()
        {
            lock (_sync)
            {
                _categoryEngine.Dispose();
                _priorityEngine.Dispose();
            }
        }

        /// <summary>
        /// Score sütununun "slot names" bilgisi, skor dizisindeki her konumun hangi etikete ait olduğunu söyler.
        /// Bu bilgi yoksa (beklenmez) etiket sütununun anahtar değerlerine bakılır.
        /// </summary>
        private static string[] ReadScoreSlotNames(DataViewSchema outputSchema)
        {
            VBuffer<ReadOnlyMemory<char>> names = default;
            DataViewSchema.Column scoreColumn = outputSchema["Score"];
            if (scoreColumn.HasSlotNames())
            {
                scoreColumn.GetSlotNames(ref names);
            }
            else
            {
                outputSchema[nameof(RequestTextInput.Label)].GetKeyValues(ref names);
            }

            return names.DenseValues().Select(n => n.ToString()).ToArray();
        }
    }
}
