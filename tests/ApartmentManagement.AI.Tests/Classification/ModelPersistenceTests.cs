using System.Text.Json;
using ApartmentManagement.AI.Classification;
using ApartmentManagement.AI.Models;
using ApartmentManagement.AI.Tests.TestSupport;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.AI.Tests.Classification;

/// <summary>Kaydedilmiş model dosyalarının eski/bozuk olduğu durumlar ve yeniden eğitim.</summary>
public class ModelPersistenceTests : IClassFixture<TrainedClassifierFixture>
{
    private readonly TrainedClassifierFixture _fixture;

    public ModelPersistenceTests(TrainedClassifierFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task StaleModel_WhenDatasetHashDiffers_IsRetrainedFromDataset()
    {
        using TempDirectory copy = _fixture.ModelDirectory.CopyToNew();
        string reportPath = Path.Combine(copy.Path, MlNetRequestClassificationService.ReportFileName);
        ModelTrainingReport report = JsonSerializer.Deserialize<ModelTrainingReport>(File.ReadAllText(reportPath))!;
        File.WriteAllText(reportPath, JsonSerializer.Serialize(report with { DatasetSha256 = "ESKI-VERI-SETI" }));

        using var service = new MlNetRequestClassificationService(_fixture.CreateOptions(copy.Path));
        var result = await service.ClassifyAsync("Asansörde mahsur kaldım");

        Assert.Equal(ModelLoadSource.TrainedFromDataset, service.LoadSource);
        Assert.Equal(RequestCategory.Elevator, result.PredictedCategory);
        ModelTrainingReport rewritten = JsonSerializer.Deserialize<ModelTrainingReport>(File.ReadAllText(reportPath))!;
        Assert.Equal(_fixture.Report.DatasetSha256, rewritten.DatasetSha256);
    }

    [Fact]
    public async Task CorruptModelFile_IsReplacedByRetraining()
    {
        using TempDirectory copy = _fixture.ModelDirectory.CopyToNew();
        File.WriteAllText(Path.Combine(copy.Path, MlNetRequestClassificationService.CategoryModelFileName), "bozuk dosya");

        using var service = new MlNetRequestClassificationService(_fixture.CreateOptions(copy.Path));
        var result = await service.ClassifyAsync("Elektrik kesildi");

        Assert.Equal(ModelLoadSource.TrainedFromDataset, service.LoadSource);
        Assert.Equal(RequestCategory.Electrical, result.PredictedCategory);
    }

    [Fact]
    public async Task RetrainAsync_ProducesDeterministicMetricsAndKeepsServiceUsable()
    {
        using TempDirectory copy = _fixture.ModelDirectory.CopyToNew();
        using var service = new MlNetRequestClassificationService(_fixture.CreateOptions(copy.Path));

        ModelTrainingReport report = await service.RetrainAsync();
        var result = await service.ClassifyAsync("Lavabo tıkandı");

        Assert.Equal(ModelLoadSource.TrainedFromDataset, service.LoadSource);
        Assert.True(report.TrainedAtUtc >= _fixture.Report.TrainedAtUtc);
        // Sabit tohum + tek iş parçacığı → aynı veriyle aynı metrikler (tekrarlanabilir deney).
        Assert.Equal(_fixture.Report.CategoryMetrics.MicroAccuracy, report.CategoryMetrics.MicroAccuracy, 6);
        Assert.Equal(_fixture.Report.PriorityMetrics.MicroAccuracy, report.PriorityMetrics.MicroAccuracy, 6);
        Assert.Equal(RequestCategory.Plumbing, result.PredictedCategory);
    }

    [Fact]
    public async Task DatasetPathOption_UsesExternalCsvFile()
    {
        using var dir = new TempDirectory();
        string csvPath = Path.Combine(AppContext.BaseDirectory, "Datasets", "maintenance_requests_tr.csv");
        var options = new AiOptions { ModelDirectory = dir.Path, DatasetPath = csvPath };
        using var service = new MlNetRequestClassificationService(options);

        ModelTrainingReport report = await service.GetLastTrainingReportAsync();

        Assert.Equal(_fixture.Report.DatasetSha256, report.DatasetSha256);
        Assert.Equal(_fixture.Report.TotalSamples, report.TotalSamples);
    }

    [Fact]
    public async Task StaleModel_WhenTrainingFingerprintDiffers_IsRetrainedFromDataset()
    {
        // Regresyon (QA M3): algoritma/tohum/pipeline sürümü değişirse eski model yüklenmemeli.
        using TempDirectory copy = _fixture.ModelDirectory.CopyToNew();
        string reportPath = Path.Combine(copy.Path, MlNetRequestClassificationService.ReportFileName);
        ModelTrainingReport report = JsonSerializer.Deserialize<ModelTrainingReport>(File.ReadAllText(reportPath))!;
        Assert.False(string.IsNullOrEmpty(report.TrainingFingerprint));
        File.WriteAllText(reportPath, JsonSerializer.Serialize(report with { TrainingFingerprint = "v0|eski-ayarlar" }));

        using var service = new MlNetRequestClassificationService(_fixture.CreateOptions(copy.Path));
        await service.ClassifyAsync("Asansörde mahsur kaldım");

        Assert.Equal(ModelLoadSource.TrainedFromDataset, service.LoadSource);
        ModelTrainingReport rewritten = JsonSerializer.Deserialize<ModelTrainingReport>(File.ReadAllText(reportPath))!;
        Assert.Equal(report.TrainingFingerprint, rewritten.TrainingFingerprint);
    }
}
