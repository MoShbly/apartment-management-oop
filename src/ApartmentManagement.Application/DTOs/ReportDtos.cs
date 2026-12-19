using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.DTOs;

/// <summary>Rapor tablosu satırı (grid/grafik için): etiket, adet ve yüzde.</summary>
public sealed record ReportRowDto(string Label, int Count, double Percentage);

/// <summary>
/// Talep raporu. Sözlükler (Dictionary) LINQ GroupBy ile oluşturulur ve her enum değerini içerir
/// (hiç talep yoksa değeri 0), böylece rapor her zaman aynı satırları gösterir.
/// </summary>
public sealed record RequestReportDto(
    int TotalRequests,
    IReadOnlyDictionary<RequestCategory, int> ByCategory,
    IReadOnlyDictionary<RequestPriority, int> ByPriority,
    IReadOnlyDictionary<RequestStatus, int> ByStatus,
    IReadOnlyList<ReportRowDto> CategoryRows,
    IReadOnlyList<ReportRowDto> PriorityRows,
    IReadOnlyList<ReportRowDto> StatusRows,
    IReadOnlyList<MaintenanceRequestDto> OpenHighPriority,
    int AiSuggestedCount,
    int AiOverriddenCount,
    double? AiAcceptanceRate,
    DateTime GeneratedAt);
