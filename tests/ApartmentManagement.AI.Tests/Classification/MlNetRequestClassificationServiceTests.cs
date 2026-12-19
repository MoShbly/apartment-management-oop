using ApartmentManagement.AI.Classification;
using ApartmentManagement.AI.Tests.TestSupport;
using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.AI.Tests.Classification;

/// <summary>Eğitilmiş gerçek ML.NET modeliyle uçtan uca testler (model sınıf başına bir kez eğitilir).</summary>
public class MlNetRequestClassificationServiceTests : IClassFixture<TrainedClassifierFixture>
{
    private readonly TrainedClassifierFixture _fixture;

    public MlNetRequestClassificationServiceTests(TrainedClassifierFixture fixture)
    {
        _fixture = fixture;
    }

    private MlNetRequestClassificationService Service => _fixture.Service;

    [Fact]
    public void FirstUse_TrainsFromBundledDatasetAndSavesModelFiles()
    {
        Assert.Equal(ModelLoadSource.TrainedFromDataset, Service.LoadSource);
        Assert.True(File.Exists(Path.Combine(_fixture.ModelDirectory.Path, MlNetRequestClassificationService.CategoryModelFileName)));
        Assert.True(File.Exists(Path.Combine(_fixture.ModelDirectory.Path, MlNetRequestClassificationService.PriorityModelFileName)));
        Assert.True(File.Exists(Path.Combine(_fixture.ModelDirectory.Path, MlNetRequestClassificationService.ReportFileName)));
    }

    [Fact]
    public void TrainingReport_CategoryModelAccuracyOnHeldOutSplitIsAboveThreshold()
    {
        // Ölçülen (tohum 42, %20 test): MicroAccuracy ≈ 0.88, MacroAccuracy ≈ 0.89. Eşik bilinçli olarak daha düşük.
        var metrics = _fixture.Report.CategoryMetrics;

        Assert.True(metrics.MicroAccuracy >= 0.75, $"MicroAccuracy = {metrics.MicroAccuracy:F3}");
        Assert.True(metrics.MacroAccuracy >= 0.75, $"MacroAccuracy = {metrics.MacroAccuracy:F3}");
        Assert.True(metrics.LogLoss < 1.0, $"LogLoss = {metrics.LogLoss:F3}");
        Assert.True(metrics.TestCount > 0);
        Assert.Equal(_fixture.Report.TotalSamples, metrics.TrainCount + metrics.TestCount);
        Assert.Equal(6, metrics.PerClass.Count);
        Assert.Contains("Elevator", metrics.ConfusionMatrixText);
    }

    [Fact]
    public void TrainingReport_PriorityModelBeatsRandomGuessing()
    {
        // Ölçülen: MicroAccuracy ≈ 0.63 (öncelik, kategoriden daha zor bir görev). Rastgele tahmin ≈ 0.33.
        var metrics = _fixture.Report.PriorityMetrics;

        Assert.True(metrics.MicroAccuracy >= 0.5, $"MicroAccuracy = {metrics.MicroAccuracy:F3}");
        Assert.Equal(3, metrics.PerClass.Count);
    }

    [Fact]
    public async Task ClassifyAsync_BriefExample_IsElevatorWithHighPriority()
    {
        ClassificationResult result = await Service.ClassifyAsync("15. katta asansör çalışmıyor ve kapısı açılmıyor.");

        Assert.Equal(RequestCategory.Elevator, result.PredictedCategory);
        Assert.Equal(RequestPriority.High, result.SuggestedPriority);
        Assert.Contains("Asansör arızası tespit edildi", result.Explanation);
        Assert.False(result.IsLowConfidence);
    }

    [Theory]
    [InlineData("Asansör 4. katta takılı kaldı", RequestCategory.Elevator)]
    [InlineData("asansor calismiyor", RequestCategory.Elevator)]
    [InlineData("Elektrik kesildi", RequestCategory.Electrical)]
    [InlineData("Merdiven ışıkları yanmıyor", RequestCategory.Electrical)]
    [InlineData("Lavabo tıkandı", RequestCategory.Plumbing)]
    [InlineData("Boru patladı su basıyor", RequestCategory.Plumbing)]
    [InlineData("Merdivenler çok kirli", RequestCategory.Cleaning)]
    [InlineData("Koridor çok kirli", RequestCategory.Cleaning)]
    [InlineData("Kapı kilidi kırık", RequestCategory.Security)]
    [InlineData("Giriş kapısı kilitlenmiyor", RequestCategory.Security)]
    [InlineData("Bahçedeki çimler uzamış", RequestCategory.Other)]
    [InlineData("Balkon boyası döküldü", RequestCategory.Other)]
    public async Task ClassifyAsync_ClearExamples_PredictExpectedCategory(string description, RequestCategory expected)
    {
        ClassificationResult result = await Service.ClassifyAsync(description);

        Assert.Equal(expected, result.PredictedCategory);
    }

    [Theory]
    [InlineData("Mutfakta gaz kokusu var", RequestPriority.High)]
    [InlineData("Elektrik kesildi", RequestPriority.High)]
    [InlineData("Merdiven ışıkları yanmıyor", RequestPriority.Medium)]
    [InlineData("Merdivenler çok kirli", RequestPriority.Low)]
    [InlineData("Bahçedeki çimler uzamış", RequestPriority.Low)]
    public async Task ClassifyAsync_ClearExamples_SuggestExpectedPriority(string description, RequestPriority expected)
    {
        ClassificationResult result = await Service.ClassifyAsync(description);

        Assert.Equal(expected, result.SuggestedPriority);
    }

    [Fact]
    public async Task ClassifyAsync_ScoresCoverAllCategoriesAndSumToOne()
    {
        ClassificationResult result = await Service.ClassifyAsync("Banyoda su sızıntısı var");

        Assert.Equal(Enum.GetValues<RequestCategory>().Length, result.CategoryScores.Count);
        Assert.All(Enum.GetValues<RequestCategory>(), c => Assert.True(result.CategoryScores.ContainsKey(c)));
        Assert.InRange(result.CategoryScores.Values.Sum(), 0.99f, 1.01f);
        Assert.All(result.CategoryScores.Values, s => Assert.InRange(s, 0f, 1f));

        // Güven = en yüksek skor ve o skor tahmin edilen kategoriye ait olmalı.
        Assert.Equal(result.CategoryScores.Values.Max(), result.CategoryConfidence);
        Assert.Equal(result.CategoryScores[result.PredictedCategory], result.CategoryConfidence);
        Assert.InRange(result.PriorityConfidence, 0f, 1f);
    }

    [Theory]
    [InlineData("asdkj qwe zxc")]
    [InlineData("xyzzy")]
    [InlineData("lorem ipsum dolor")]
    public async Task ClassifyAsync_Gibberish_LowConfidenceFlagMatchesThreshold(string gibberish)
    {
        ClassificationResult result = await Service.ClassifyAsync(gibberish);

        Assert.Equal(result.CategoryConfidence < Service.Options.LowConfidenceThreshold, result.IsLowConfidence);
        if (result.IsLowConfidence)
        {
            Assert.Contains("Model bu tahminden emin değil", result.Explanation);
        }
    }

    [Fact]
    public async Task ClassifyAsync_KnownGibberish_IsFlaggedAsLowConfidence()
    {
        // Ölçülen: "asdkj qwe zxc" → Other, güven ≈ 0.42 (< 0.5). Model tanımadığı metinde emin olmadığını belirtir.
        ClassificationResult result = await Service.ClassifyAsync("asdkj qwe zxc");

        Assert.True(result.IsLowConfidence, $"Güven = {result.CategoryConfidence:F2}");
        Assert.Contains("Lütfen kategoriyi kontrol edin.", result.Explanation);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public async Task ClassifyAsync_EmptyInput_ThrowsDomainValidationException(string description)
    {
        var ex = await Assert.ThrowsAsync<DomainValidationException>(() => Service.ClassifyAsync(description));

        Assert.Equal("Description", ex.FieldName);
        Assert.Contains("boş olamaz", ex.Message);
    }

    [Fact]
    public async Task ClassifyAsync_NullInput_ThrowsDomainValidationException()
    {
        await Assert.ThrowsAsync<DomainValidationException>(() => Service.ClassifyAsync(null!));
    }

    [Fact]
    public async Task ClassifyAsync_PunctuationOnly_ThrowsDomainValidationException()
    {
        await Assert.ThrowsAsync<DomainValidationException>(() => Service.ClassifyAsync("?!... ,,"));
    }

    [Fact]
    public async Task ClassifyAsync_CancelledToken_Throws()
    {
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Service.ClassifyAsync("Asansör bozuk", cts.Token));
    }

    [Fact]
    public async Task NewInstance_LoadsSavedModelFromDiskWithoutRetraining()
    {
        using TempDirectory copy = _fixture.ModelDirectory.CopyToNew();
        DateTime categoryModelWriteTime = File.GetLastWriteTimeUtc(
            Path.Combine(copy.Path, MlNetRequestClassificationService.CategoryModelFileName));
        using var reloaded = new MlNetRequestClassificationService(_fixture.CreateOptions(copy.Path));

        ClassificationResult fromDisk = await reloaded.ClassifyAsync("15. katta asansör çalışmıyor ve kapısı açılmıyor.");
        ClassificationResult original = await Service.ClassifyAsync("15. katta asansör çalışmıyor ve kapısı açılmıyor.");

        Assert.Equal(ModelLoadSource.LoadedFromDisk, reloaded.LoadSource);
        Assert.Equal(_fixture.Report.TrainedAtUtc, (await reloaded.GetLastTrainingReportAsync()).TrainedAtUtc);
        Assert.Equal(categoryModelWriteTime, File.GetLastWriteTimeUtc(
            Path.Combine(copy.Path, MlNetRequestClassificationService.CategoryModelFileName)));
        Assert.Equal(original.PredictedCategory, fromDisk.PredictedCategory);
        Assert.Equal(original.SuggestedPriority, fromDisk.SuggestedPriority);
        Assert.Equal(original.CategoryConfidence, fromDisk.CategoryConfidence, 0.0001f);
    }

    [Fact]
    public async Task ClassifyAsync_ParallelCalls_AreThreadSafe()
    {
        ClassificationResult expected = await Service.ClassifyAsync("Mutfak lavabosu tıkandı");
        var results = new ClassificationResult[20];

        await Parallel.ForAsync(0, results.Length, async (i, ct) =>
        {
            results[i] = await Service.ClassifyAsync("Mutfak lavabosu tıkandı", ct);
        });

        Assert.All(results, r =>
        {
            Assert.Equal(expected.PredictedCategory, r.PredictedCategory);
            Assert.Equal(expected.CategoryConfidence, r.CategoryConfidence, 0.0001f);
        });
    }

    [Fact]
    public async Task FirstUse_ConcurrentCallsOnUnloadedService_LoadModelOnce()
    {
        using TempDirectory copy = _fixture.ModelDirectory.CopyToNew();
        using var fresh = new MlNetRequestClassificationService(_fixture.CreateOptions(copy.Path));

        Task<ClassificationResult>[] tasks = Enumerable.Range(0, 20)
            .Select(_ => Task.Run(() => fresh.ClassifyAsync("Elektrik kesildi")))
            .ToArray();
        ClassificationResult[] results = await Task.WhenAll(tasks);

        Assert.Equal(ModelLoadSource.LoadedFromDisk, fresh.LoadSource);
        Assert.All(results, r => Assert.Equal(RequestCategory.Electrical, r.PredictedCategory));
    }
}
