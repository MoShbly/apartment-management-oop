using ApartmentManagement.AI.Classification;
using ApartmentManagement.AI.Models;

namespace ApartmentManagement.AI.Tests.TestSupport;

/// <summary>
/// Modeli test sınıfı başına YALNIZCA BİR KEZ eğitir (eğitim birkaç saniye sürer) ve geçici klasöre kaydeder.
/// </summary>
public sealed class TrainedClassifierFixture : IAsyncLifetime
{
    public TempDirectory ModelDirectory { get; } = new();

    public MlNetRequestClassificationService Service { get; private set; } = null!;

    public ModelTrainingReport Report { get; private set; } = null!;

    public AiOptions CreateOptions(string? modelDirectory = null) => new()
    {
        ModelDirectory = modelDirectory ?? ModelDirectory.Path
    };

    public async Task InitializeAsync()
    {
        Service = new MlNetRequestClassificationService(CreateOptions());
        Report = await Service.GetLastTrainingReportAsync(); // klasör boş → eğitir ve kaydeder
    }

    public Task DisposeAsync()
    {
        Service.Dispose();
        ModelDirectory.Dispose();
        return Task.CompletedTask;
    }
}
