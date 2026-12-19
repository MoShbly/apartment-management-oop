using ApartmentManagement.AI.Classification;
using ApartmentManagement.AI.Models;
using ApartmentManagement.AI.Tests.TestSupport;
using ApartmentManagement.AI.Training;
using ApartmentManagement.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.AI.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddAiClassification_RegistersSameSingletonForBothInterfaces()
    {
        using var dir = new TempDirectory();
        var services = new ServiceCollection();
        services.AddAiClassification(new AiOptions { ModelDirectory = dir.Path });

        using ServiceProvider provider = services.BuildServiceProvider();
        var classification = provider.GetRequiredService<IRequestClassificationService>();
        var training = provider.GetRequiredService<IModelTrainingService>();

        Assert.IsType<MlNetRequestClassificationService>(classification);
        Assert.Same(classification, training);
        Assert.Same(classification, provider.GetRequiredService<IRequestClassificationService>());
        Assert.Equal(dir.Path, provider.GetRequiredService<AiOptions>().ModelDirectory);
    }

    [Fact]
    public void AddAiClassification_WithoutOptions_UsesLocalApplicationDataDefault()
    {
        var services = new ServiceCollection();
        services.AddAiClassification();

        using ServiceProvider provider = services.BuildServiceProvider();
        AiOptions options = provider.GetRequiredService<AiOptions>();

        // Servis çözülmez (model yüklenmez) → kullanıcının gerçek klasörüne dokunulmaz.
        Assert.Equal(AiOptions.GetDefaultModelDirectory(), options.ModelDirectory);
        Assert.EndsWith(Path.Combine("ApartmentManagement", "MLModels"), options.ModelDirectory);
        Assert.Equal(0.5f, options.LowConfidenceThreshold);
    }

    [Theory]
    [InlineData(-0.1f, 0.2)]
    [InlineData(1.1f, 0.2)]
    [InlineData(0.5f, 0.0)]
    [InlineData(0.5f, 1.0)]
    public void AddAiClassification_InvalidOptions_Throws(float threshold, double testFraction)
    {
        var services = new ServiceCollection();
        var options = new AiOptions { LowConfidenceThreshold = threshold, TestFraction = testFraction };

        Assert.ThrowsAny<ArgumentException>(() => services.AddAiClassification(options));
    }
}
