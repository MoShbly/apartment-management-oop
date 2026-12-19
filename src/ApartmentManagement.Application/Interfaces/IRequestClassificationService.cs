using ApartmentManagement.Application.DTOs;

namespace ApartmentManagement.Application.Interfaces;

/// <summary>
/// Soyutlama: arıza açıklamasını sınıflandıran servis sözleşmesi.
/// Application katmanı yalnızca bu arayüzü bilir; gerçek uygulama (ML.NET) AI projesindedir.
/// Böylece makine öğrenmesi modeli, iş mantığı değiştirilmeden değiştirilebilir.
/// </summary>
public interface IRequestClassificationService
{
    /// <summary>Açıklamaya göre kategori ve öncelik önerir. Sonuç yalnızca bir öneridir; kullanıcı değiştirebilir.</summary>
    Task<ClassificationResult> ClassifyAsync(string description, CancellationToken ct = default);
}
