using System.Globalization;
using System.Text;

using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Application.Mappings;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Interfaces;

namespace ApartmentManagement.Application.Services;

/// <summary>Talep raporları ve CSV dışa aktarma. Hesaplamalar LINQ ile bellekte yapılır.</summary>
public sealed class ReportService : IReportService
{
    private static readonly string[] CsvHeader =
    [
        "Id", "Başlık", "Açıklama", "Kategori", "Öncelik", "Durum", "Sakin", "Daire",
        "AI Önerisi", "AI Güveni", "AI Önerisi Değiştirildi", "Oluşturulma (UTC)", "Güncelleme (UTC)"
    ];

    private readonly IMaintenanceRequestRepository _requests;

    public ReportService(IMaintenanceRequestRepository requests)
    {
        _requests = requests;
    }

    public async Task<RequestReportDto> GetRequestReportAsync(CancellationToken ct = default)
    {
        var requests = await _requests.GetAllAsync(ct);
        var total = requests.Count;

        var byCategory = CountByEnum(requests, r => r.Category);
        var byPriority = CountByEnum(requests, r => r.Priority);
        var byStatus = CountByEnum(requests, r => r.Status);

        var openHighPriority = requests
            .Where(r => r.IsOpen && r.Priority == RequestPriority.High)
            .OrderBy(r => r.CreatedAt)
            .Select(r => r.ToDto())
            .ToList();

        // AI istatistikleri: önerinin kabul edilme oranı = (öneri alan - değiştirilen) / öneri alan.
        var aiSuggested = requests.Count(r => r.AiSuggestedCategory.HasValue);
        var aiOverridden = requests.Count(r => r.IsAiSuggestionOverridden);
        double? acceptanceRate = aiSuggested == 0 ? null : (double)(aiSuggested - aiOverridden) / aiSuggested;

        return new RequestReportDto(
            total,
            byCategory,
            byPriority,
            byStatus,
            ToRows(byCategory, c => c.ToDisplayName(), total),
            ToRows(byPriority, p => p.ToDisplayName(), total),
            ToRows(byStatus, s => s.ToDisplayName(), total),
            openHighPriority,
            aiSuggested,
            aiOverridden,
            acceptanceRate,
            DateTime.UtcNow);
    }

    public async Task<string> ExportRequestsCsvAsync(RequestFilterDto? filter = null, CancellationToken ct = default)
    {
        var requests = filter is null
            ? await _requests.GetAllAsync(ct)
            : await _requests.FilterAsync(
                filter.Category,
                filter.Priority,
                filter.Status,
                string.IsNullOrWhiteSpace(filter.SearchText) ? null : filter.SearchText.Trim(),
                ct);

        var csv = new StringBuilder();
        CsvFormatter.AppendRow(csv, CsvHeader);
        foreach (var dto in requests.OrderBy(r => r.Id).Select(r => r.ToDto()))
        {
            CsvFormatter.AppendRow(csv, ToCsvFields(dto));
        }

        return csv.ToString();
    }

    /// <summary>
    /// Generic + LINQ: talepleri verilen enum alanına göre gruplar (GroupBy) ve sayar.
    /// Sonra Enum.GetValues ile TÜM enum değerleri sözlüğe eklenir; hiç talebi olmayan değer 0 olur.
    /// </summary>
    private static Dictionary<TEnum, int> CountByEnum<TEnum>(
        IEnumerable<MaintenanceRequest> requests,
        Func<MaintenanceRequest, TEnum> keySelector)
        where TEnum : struct, Enum
    {
        var counts = requests
            .GroupBy(keySelector)
            .ToDictionary(g => g.Key, g => g.Count());

        return Enum.GetValues<TEnum>().ToDictionary(value => value, value => counts.GetValueOrDefault(value));
    }

    private static List<ReportRowDto> ToRows<TEnum>(
        IReadOnlyDictionary<TEnum, int> counts,
        Func<TEnum, string> label,
        int total)
        where TEnum : struct, Enum
    {
        return Enum.GetValues<TEnum>()
            .Select(value => new ReportRowDto(
                label(value),
                counts[value],
                total == 0 ? 0 : Math.Round(100.0 * counts[value] / total, 1, MidpointRounding.AwayFromZero)))
            .ToList();
    }

    private static string?[] ToCsvFields(MaintenanceRequestDto dto) =>
    [
        dto.Id.ToString(CultureInfo.InvariantCulture),
        dto.Title,
        dto.Description,
        dto.CategoryDisplay,
        dto.PriorityDisplay,
        dto.StatusDisplay,
        dto.ResidentFullName,
        dto.ApartmentNumber,
        dto.AiSuggestedCategoryDisplay,
        dto.AiConfidence.HasValue
            ? "%" + Math.Round(dto.AiConfidence.Value * 100, MidpointRounding.AwayFromZero).ToString(CultureInfo.InvariantCulture)
            : null,
        dto.AiSuggestedCategory.HasValue ? (dto.IsAiSuggestionOverridden ? "Evet" : "Hayır") : null,
        FormatDate(dto.CreatedAt),
        dto.UpdatedAt.HasValue ? FormatDate(dto.UpdatedAt.Value) : null
    ];

    private static string FormatDate(DateTime value) =>
        value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
}
