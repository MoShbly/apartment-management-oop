using ApartmentManagement.Application.DTOs;

namespace ApartmentManagement.Application.Interfaces;

/// <summary>Soyutlama: raporlama ve CSV dışa aktarma.</summary>
public interface IReportService
{
    Task<RequestReportDto> GetRequestReportAsync(CancellationToken ct = default);

    /// <summary>
    /// Talepleri CSV metni olarak döndürür (ayraç virgül, tüm alanlar tırnak içinde, satır sonu CRLF).
    /// Excel'de Türkçe karakterlerin doğru görünmesi için dosyaya UTF-8 BOM ile yazılmalıdır
    /// (örn. File.WriteAllTextAsync(path, csv, Encoding.UTF8)).
    /// </summary>
    Task<string> ExportRequestsCsvAsync(RequestFilterDto? filter = null, CancellationToken ct = default);
}
