using ApartmentManagement.Application.DTOs;

namespace ApartmentManagement.Application.Interfaces;

/// <summary>Soyutlama: ana ekran özet sayıları.</summary>
public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default);
}
