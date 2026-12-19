using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Infrastructure.Persistence.Context;
using ApartmentManagement.Infrastructure.Search;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Repositories;

/// <summary>Talep deposu. Talepler sakin ve daire bilgileriyle birlikte, en yeniden eskiye sıralı yüklenir.</summary>
public class MaintenanceRequestRepository : Repository<MaintenanceRequest>, IMaintenanceRequestRepository
{
    public MaintenanceRequestRepository(AppDbContext context)
        : base(context)
    {
    }

    /// <summary>
    /// Kategori/öncelik/durum filtreleri veritabanında (SQL WHERE) uygulanır; başlık/açıklama araması
    /// Türkçe karakter duyarsız olması için bellekte yapılır (bkz. <see cref="TextSearch"/>).
    /// </summary>
    public async Task<IReadOnlyList<MaintenanceRequest>> FilterAsync(
        RequestCategory? category = null,
        RequestPriority? priority = null,
        RequestStatus? status = null,
        string? searchText = null,
        CancellationToken ct = default)
    {
        var query = Query();

        if (category.HasValue)
        {
            query = query.Where(r => r.Category == category.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(r => r.Priority == priority.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(r => r.Status == status.Value);
        }

        var requests = await ApplyDefaultOrder(query).ToListAsync(ct);
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return requests;
        }

        var normalized = TextSearch.Normalize(searchText.Trim());
        return requests
            .Where(r => TextSearch.ContainsAny(normalized, r.Title, r.Description))
            .ToList();
    }

    public Task<int> CountByStatusAsync(RequestStatus status, CancellationToken ct = default)
    {
        return Set.CountAsync(r => r.Status == status, ct);
    }

    public Task<int> CountByPriorityAsync(RequestPriority priority, CancellationToken ct = default)
    {
        return Set.CountAsync(r => r.Priority == priority, ct);
    }

    protected override IQueryable<MaintenanceRequest> Query() =>
        Set.Include(r => r.Resident).Include(r => r.Apartment);

    protected override IQueryable<MaintenanceRequest> ApplyDefaultOrder(IQueryable<MaintenanceRequest> query) =>
        query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id);
}