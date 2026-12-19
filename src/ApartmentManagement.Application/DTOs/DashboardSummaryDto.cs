namespace ApartmentManagement.Application.DTOs;

/// <summary>Ana ekran özet sayıları (veritabanındaki gerçek verilerden hesaplanır).
/// <see cref="HighPriorityRequests"/> yalnızca açık (Beklemede/İşlemde) yüksek öncelikli talepleri sayar.</summary>
public sealed record DashboardSummaryDto(
    int TotalApartments,
    int TotalResidents,
    int TotalRequests,
    int PendingRequests,
    int InProgressRequests,
    int CompletedRequests,
    int HighPriorityRequests)
{
    /// <summary>Açık talepler = Beklemede + İşlemde.</summary>
    public int OpenRequests => PendingRequests + InProgressRequests;
}
