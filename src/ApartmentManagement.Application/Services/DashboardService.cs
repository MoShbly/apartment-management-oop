using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Interfaces;

namespace ApartmentManagement.Application.Services;

/// <summary>Ana ekran sayıları; her değer veritabanındaki gerçek kayıtlardan sayılır.</summary>
public sealed class DashboardService : IDashboardService
{
    private readonly IApartmentRepository _apartments;
    private readonly IResidentRepository _residents;
    private readonly IMaintenanceRequestRepository _requests;

    public DashboardService(
        IApartmentRepository apartments,
        IResidentRepository residents,
        IMaintenanceRequestRepository requests)
    {
        _apartments = apartments;
        _residents = residents;
        _requests = requests;
    }

    /// <summary>
    /// Sorgular bilerek sırayla (await ile tek tek) çalıştırılır: EF Core DbContext aynı anda
    /// birden fazla sorguyu desteklemez, bu yüzden Task.WhenAll kullanılmaz.
    /// </summary>
    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var totalApartments = await _apartments.CountAsync(ct);
        var totalResidents = await _residents.CountAsync(ct);
        var totalRequests = await _requests.CountAsync(ct);
        var pending = await _requests.CountByStatusAsync(RequestStatus.Pending, ct);
        var inProgress = await _requests.CountByStatusAsync(RequestStatus.InProgress, ct);
        var completed = await _requests.CountByStatusAsync(RequestStatus.Completed, ct);
        // Yalnızca AÇIK (Beklemede/İşlemde) yüksek öncelikli talepler: kapanmış acil talepler artık iş yükü değildir.
        // Raporlar ekranındaki "açık yüksek öncelikli" listesiyle aynı tanım kullanılır.
        var highPriority = (await _requests.FilterAsync(priority: RequestPriority.High, ct: ct)).Count(r => r.IsOpen);

        return new DashboardSummaryDto(
            totalApartments,
            totalResidents,
            totalRequests,
            pending,
            inProgress,
            completed,
            highPriority);
    }
}
