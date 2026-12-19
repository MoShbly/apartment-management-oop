using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.Tests.Fakes;

/// <summary>Sahte AI servisi: sabit bir sonuç döndürür ve gelen açıklamayı kaydeder.</summary>
internal sealed class FakeClassificationService : IRequestClassificationService
{
    public ClassificationResult Result { get; set; } = new(
        RequestCategory.Elevator,
        0.91f,
        RequestPriority.High,
        0.8f,
        "Asansör arızası tespit edildi.",
        new Dictionary<RequestCategory, float> { [RequestCategory.Elevator] = 0.91f },
        IsLowConfidence: false);

    public int CallCount { get; private set; }

    public string? LastDescription { get; private set; }

    public Task<ClassificationResult> ClassifyAsync(string description, CancellationToken ct = default)
    {
        CallCount++;
        LastDescription = description;
        return Task.FromResult(Result);
    }
}
