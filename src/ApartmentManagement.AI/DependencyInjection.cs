using ApartmentManagement.AI.Classification;
using ApartmentManagement.AI.Models;
using ApartmentManagement.AI.Training;
using ApartmentManagement.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.AI;

/// <summary>AI katmanının servislerini DI kapsayıcısına (container) kaydeder.</summary>
public static class DependencyInjection
{
    /// <summary>
    /// ML.NET sınıflandırma servisini Singleton olarak kaydeder: model bir kez yüklenir ve
    /// uygulama boyunca paylaşılır (her istekte yeniden eğitmek/yüklemek çok yavaş olurdu).
    /// Aynı nesne hem <see cref="IRequestClassificationService"/> hem <see cref="IModelTrainingService"/> olarak çözülür.
    /// </summary>
    public static IServiceCollection AddAiClassification(this IServiceCollection services, AiOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        AiOptions resolved = options ?? new AiOptions();
        resolved.Validate();

        services.AddSingleton(resolved);
        services.AddSingleton<MlNetRequestClassificationService>();
        services.AddSingleton<IRequestClassificationService>(sp => sp.GetRequiredService<MlNetRequestClassificationService>());
        services.AddSingleton<IModelTrainingService>(sp => sp.GetRequiredService<MlNetRequestClassificationService>());
        return services;
    }
}
