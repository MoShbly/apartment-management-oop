using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Domain.Interfaces;

/// <summary>Talebe özgü sorgular. Liste dönen sorgular Resident ve Apartment navigasyonlarını da yükler.</summary>
public interface IMaintenanceRequestRepository : IRepository<MaintenanceRequest>
{
    /// <summary>Null verilen filtreler uygulanmaz; <paramref name="searchText"/> başlık/açıklamada aranır.</summary>
    Task<IReadOnlyList<MaintenanceRequest>> FilterAsync(
        RequestCategory? category = null,
        RequestPriority? priority = null,
        RequestStatus? status = null,
        string? searchText = null,
        CancellationToken ct = default);

    Task<int> CountByStatusAsync(RequestStatus status, CancellationToken ct = default);

    Task<int> CountByPriorityAsync(RequestPriority priority, CancellationToken ct = default);
}
