using System.Globalization;
using System.Text;
using ApartmentManagement.AI.Models;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using Microsoft.ML.Transforms.Text;

namespace ApartmentManagement.AI.Training;

/// <summary>Eğitilmiş bir modelin kendisi, giriş şeması (kaydetmek için gerekli) ve test metrikleri.</summary>
/// <param name="Transformer">Eğitilmiş ML.NET boru hattı (pipeline).</param>
/// <param name="InputSchema">Modelin beklediği giriş sütunları.</param>
/// <param name="Metrics">Ayrılmış test kümesindeki başarım.</param>
public sealed record TrainedModel(ITransformer Transformer, DataViewSchema InputSchema, ModelMetrics Metrics);

/// <summary>
/// ML.NET ile metin sınıflandırma modeli eğitir, değerlendirir, kaydeder ve yükler.
///
/// Boru hattı (pipeline):
///   1) MapValueToKey("Label")  : metin etiketleri ("Elevator") sayısal anahtara çevirir,
///   2) FeaturizeText           : açıklamayı sayısal özellik vektörüne çevirir
///                                (kelime 1-gram + karakter 4-gram sayımları, L2 normalize),
///   3) SdcaMaximumEntropy      : çok sınıflı lojistik regresyon (her sınıf için olasılık üretir),
///   4) MapKeyToValue           : tahmin edilen anahtarı tekrar metin etikete çevirir.
///
/// Neden karakter n-gram? Türkçe eklemeli bir dildir ("asansör", "asansörde", "asansörün").
/// Karakter parçaları ("asan", "sans") bu ekli biçimlerin ortak kökünü yakalar.
///
/// Seçimler ölçüme dayanır (5 katlı çapraz doğrulama, tohum 42): kelime 1-gram + karakter 4-gram,
/// kelime 2-gram / karakter 3-gram / yalnız kelime seçeneklerine göre benzer doğruluk ama en düşük log-loss
/// verdi; ayrıca anlamsız girdide (ör. "asdkj qwe") düşük güven üretti. Algoritma: aynı ayrılmış test
/// kümesinde SDCA, LBFGS'ten belirgin biçimde daha doğru çıktığı için varsayılandır (<see cref="AiOptions.Algorithm"/>).
///
/// Değerlendirme ve son model: Önce veri %80 eğitim / %20 test olarak (sabit tohumla) bölünür ve model
/// yalnızca eğitim kısmıyla eğitilip test kısmında ölçülür — böylece metrikler modelin HİÇ GÖRMEDİĞİ
/// örneklerdeki başarıyı gösterir. Ardından kullanıcıya verilen son model TÜM veriyle yeniden eğitilir:
/// veri seti küçük olduğu için her örnek değerlidir; raporlanan metrikler ise dürüst kalır (iyimser değil,
/// hatta son model biraz daha iyi olabilir).
/// </summary>
public sealed class ModelTrainer
{
    /// <summary>Kategori modelinin adı (rapor ve dosya adlarında kullanılır).</summary>
    public const string CategoryModelName = "Category";

    /// <summary>Öncelik modelinin adı.</summary>
    public const string PriorityModelName = "Priority";

    private const string LabelColumn = nameof(RequestTextInput.Label);
    private const string DescriptionColumn = nameof(RequestTextInput.Description);
    private const string FeaturesColumn = "Features";
    private const string PredictedLabelColumn = "PredictedLabel";

    private readonly MLContext _mlContext;
    private readonly AiOptions _options;

    public ModelTrainer(MLContext mlContext, AiOptions options)
    {
        _mlContext = mlContext ?? throw new ArgumentNullException(nameof(mlContext));
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>Kategori modelini eğitir (etiket = Category sütunu).</summary>
    public TrainedModel TrainCategoryModel(IReadOnlyList<LabeledRequest> samples) =>
        Train(samples, CategoryModelName, s => s.Category.ToString());

    /// <summary>Öncelik modelini eğitir (etiket = Priority sütunu). Aynı eğitim metodu, farklı etiket.</summary>
    public TrainedModel TrainPriorityModel(IReadOnlyList<LabeledRequest> samples) =>
        Train(samples, PriorityModelName, s => s.Priority.ToString());

    /// <summary>
    /// Ortak eğitim metodu: veriyi böl → eğit → test et → tüm veriyle yeniden eğit.
    /// </summary>
    /// <param name="samples">Etiketli örnekler.</param>
    /// <param name="modelName">Rapor için model adı.</param>
    /// <param name="labelSelector">Her örnekten hangi etiketin öğrenileceği (kategori veya öncelik).</param>
    public TrainedModel Train(
        IReadOnlyList<LabeledRequest> samples,
        string modelName,
        Func<LabeledRequest, string> labelSelector)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentNullException.ThrowIfNull(labelSelector);
        if (samples.Count == 0)
        {
            throw new ArgumentException("Eğitim için en az bir örnek gerekir.", nameof(samples));
        }

        // Eğitimde de tahmindeki ön işlemin AYNISI uygulanır.
        List<RequestTextInput> rows = samples
            .Select(s => new RequestTextInput
            {
                Description = TextPreprocessor.Normalize(s.Description),
                Label = labelSelector(s)
            })
            .ToList();

        IDataView allData = _mlContext.Data.LoadFromEnumerable(rows);
        DataOperationsCatalog.TrainTestData split =
            _mlContext.Data.TrainTestSplit(allData, testFraction: _options.TestFraction, seed: _options.Seed);

        IEstimator<ITransformer> pipeline = BuildPipeline();

        // 1) Değerlendirme modeli: yalnızca eğitim kümesi
        ITransformer evaluationModel = pipeline.Fit(split.TrainSet);
        IDataView testPredictions = evaluationModel.Transform(split.TestSet);
        MulticlassClassificationMetrics mlMetrics = _mlContext.MulticlassClassification.Evaluate(
            testPredictions,
            labelColumnName: LabelColumn,
            scoreColumnName: "Score",
            predictedLabelColumnName: PredictedLabelColumn);

        int trainCount = CountRows(split.TrainSet);
        int testCount = CountRows(split.TestSet);
        string[] labelNames = GetKeyNames(testPredictions.Schema[LabelColumn]);
        ModelMetrics metrics = ToModelMetrics(modelName, mlMetrics, labelNames, trainCount, testCount);

        // 2) Son model: tüm veri (bkz. sınıf açıklaması)
        ITransformer finalModel = pipeline.Fit(allData);
        return new TrainedModel(finalModel, allData.Schema, metrics);
    }

    /// <summary>Eğitim boru hattını oluşturur (henüz eğitilmemiş "tahminci" zinciri).</summary>
    public IEstimator<ITransformer> BuildPipeline()
    {
        var textOptions = new TextFeaturizingEstimator.Options
        {
            CaseMode = TextNormalizingEstimator.CaseMode.Lower,
            KeepDiacritics = false,
            KeepPunctuations = false,
            KeepNumbers = true,
            // Kelime 1-gram: her kelime bir özellik ("asansör", "kapı", "açılmıyor")
            WordFeatureExtractor = new WordBagEstimator.Options { NgramLength = 1, UseAllLengths = true },
            // Karakter 4-gram: Türkçe eklere ve yazım hatalarına karşı dayanıklılık ("asan", "sans", "ansö"...)
            CharFeatureExtractor = new WordBagEstimator.Options { NgramLength = 4, UseAllLengths = false },
            Norm = TextFeaturizingEstimator.NormFunction.L2
        };

        return _mlContext.Transforms.Conversion.MapValueToKey(LabelColumn)
            .Append(_mlContext.Transforms.Text.FeaturizeText(FeaturesColumn, textOptions, DescriptionColumn))
            .Append(CreateTrainer())
            .Append(_mlContext.Transforms.Conversion.MapKeyToValue(PredictedLabelColumn));
    }

    /// <summary>Modeli .zip dosyasına kaydeder (önce geçici dosyaya yazar, sonra taşır; yarım dosya kalmaz).</summary>
    public void Save(TrainedModel model, string path)
    {
        ArgumentNullException.ThrowIfNull(model);
        string? directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Süreçe özgü geçici dosya adı: iki uygulama aynı anda kaydetse bile çakışmaz.
        string tempPath = $"{path}.{Environment.ProcessId}.{Guid.NewGuid():N}.tmp";
        _mlContext.Model.Save(model.Transformer, model.InputSchema, tempPath);
        File.Move(tempPath, path, overwrite: true);
    }

    /// <summary>Kaydedilmiş modeli diskten yükler.</summary>
    public ITransformer Load(string path) => _mlContext.Model.Load(path, out _);

    private IEstimator<ITransformer> CreateTrainer()
    {
        // NumberOfThreads = 1: aynı veri + aynı tohum → her seferinde aynı model (tekrarlanabilir sonuç).
        return _options.Algorithm switch
        {
            TrainerAlgorithm.LbfgsMaximumEntropy => _mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                new LbfgsMaximumEntropyMulticlassTrainer.Options
                {
                    LabelColumnName = LabelColumn,
                    FeatureColumnName = FeaturesColumn,
                    NumberOfThreads = 1
                }),
            _ => _mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(
                new SdcaMaximumEntropyMulticlassTrainer.Options
                {
                    LabelColumnName = LabelColumn,
                    FeatureColumnName = FeaturesColumn,
                    NumberOfThreads = 1
                })
        };
    }

    private int CountRows(IDataView data) =>
        _mlContext.Data.CreateEnumerable<RequestTextInput>(data, reuseRowObject: true).Count();

    /// <summary>Anahtar (key) sütunundaki sınıf adlarını, anahtar sırasıyla okur.</summary>
    private static string[] GetKeyNames(DataViewSchema.Column keyColumn)
    {
        VBuffer<ReadOnlyMemory<char>> keyValues = default;
        keyColumn.GetKeyValues(ref keyValues);
        return keyValues.DenseValues().Select(v => v.ToString()).ToArray();
    }

    private ModelMetrics ToModelMetrics(
        string modelName,
        MulticlassClassificationMetrics m,
        string[] labelNames,
        int trainCount,
        int testCount)
    {
        ConfusionMatrix matrix = m.ConfusionMatrix;
        var perClass = new List<ClassMetric>();
        for (int i = 0; i < matrix.NumberOfClasses; i++)
        {
            string label = i < labelNames.Length ? labelNames[i] : $"#{i}";
            int classTestCount = (int)Math.Round(matrix.Counts[i].Sum());
            double logLoss = i < m.PerClassLogLoss.Count ? m.PerClassLogLoss[i] : double.NaN;
            perClass.Add(new ClassMetric(label, matrix.PerClassPrecision[i], matrix.PerClassRecall[i], logLoss, classTestCount));
        }

        return new ModelMetrics(
            modelName,
            _options.Algorithm.ToString(),
            m.MicroAccuracy,
            m.MacroAccuracy,
            m.LogLoss,
            m.LogLossReduction,
            perClass,
            FormatConfusionMatrix(matrix, labelNames),
            trainCount,
            testCount);
    }

    /// <summary>Karışıklık matrisini okunur bir tabloya çevirir: satır = gerçek sınıf, sütun = tahmin.</summary>
    private static string FormatConfusionMatrix(ConfusionMatrix matrix, string[] labelNames)
    {
        int n = matrix.NumberOfClasses;
        string Name(int i) => i < labelNames.Length ? labelNames[i] : $"#{i}";
        int width = Math.Max(8, Enumerable.Range(0, n).Select(i => Name(i).Length).DefaultIfEmpty(0).Max() + 1);

        var sb = new StringBuilder();
        sb.Append("Gerçek \\ Tahmin".PadRight(width + 4));
        for (int j = 0; j < n; j++)
        {
            sb.Append(Name(j).PadLeft(width));
        }

        sb.AppendLine();
        for (int i = 0; i < n; i++)
        {
            sb.Append(Name(i).PadRight(width + 4));
            for (int j = 0; j < n; j++)
            {
                sb.Append(matrix.Counts[i][j].ToString("0", CultureInfo.InvariantCulture).PadLeft(width));
            }

            sb.AppendLine();
        }

        return sb.ToString();
    }
}
