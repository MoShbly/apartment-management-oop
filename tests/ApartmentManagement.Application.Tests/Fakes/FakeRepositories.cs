using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Interfaces;

namespace ApartmentManagement.Application.Tests.Fakes;

/// <summary>Ortak sahte depo: generic + abstract taban sınıf; alt sınıflar yalnızca özel sorguları ekler.</summary>
internal abstract class FakeRepository<T> : IRepository<T>
    where T : BaseEntity
{
    protected FakeRepository(FakeDatabase db, List<T> table)
    {
        Db = db;
        Table = table;
    }

    public int UpdateCalls { get; private set; }

    protected FakeDatabase Db { get; }

    protected List<T> Table { get; }

    public Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Task.FromResult(Query().FirstOrDefault(e => e.Id == id));

    public Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<T>>(Query().ToList());

    public Task AddAsync(T entity, CancellationToken ct = default)
    {
        Db.Add(Table, entity);
        return Task.CompletedTask;
    }

    public void Update(T entity) => UpdateCalls++;

    public void Remove(T entity) => Table.Remove(entity);

    public Task<int> CountAsync(CancellationToken ct = default) => Task.FromResult(Table.Count);

    protected IEnumerable<T> Query()
    {
        Db.LoadNavigations();
        return Table;
    }

    protected static Task<IReadOnlyList<T>> ListResult(IEnumerable<T> items) =>
        Task.FromResult<IReadOnlyList<T>>(items.ToList());
}

internal sealed class FakeApartmentRepository(FakeDatabase db)
    : FakeRepository<Apartment>(db, db.Apartments), IApartmentRepository
{
    public Task<bool> ExistsByNumberAsync(string apartmentNumber, int? excludeId = null, CancellationToken ct = default) =>
        Task.FromResult(Table.Any(a => a.ApartmentNumber == apartmentNumber && a.Id != excludeId));

    public Task<IReadOnlyList<Apartment>> SearchByNumberAsync(string term, CancellationToken ct = default) =>
        ListResult(Query().Where(a => a.ApartmentNumber.Contains(term, StringComparison.OrdinalIgnoreCase)));

    public Task<bool> HasResidentsAsync(int apartmentId, CancellationToken ct = default) =>
        Task.FromResult(Db.Residents.Any(r => r.ApartmentId == apartmentId));

    public Task<bool> HasRequestsAsync(int apartmentId, CancellationToken ct = default) =>
        Task.FromResult(Db.Requests.Any(r => r.ApartmentId == apartmentId));
}

internal sealed class FakeResidentRepository(FakeDatabase db)
    : FakeRepository<Resident>(db, db.Residents), IResidentRepository
{
    public Task<IReadOnlyList<Resident>> SearchAsync(string term, CancellationToken ct = default) =>
        ListResult(Query().Where(r =>
            r.FullName.Contains(term, StringComparison.CurrentCultureIgnoreCase)
            || r.PhoneNumber.Value.Contains(term, StringComparison.Ordinal)
            || (r.Email?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false)));

    public Task<IReadOnlyList<Resident>> GetByApartmentAsync(int apartmentId, CancellationToken ct = default) =>
        ListResult(Query().Where(r => r.ApartmentId == apartmentId));

    public Task<bool> HasRequestsAsync(int residentId, CancellationToken ct = default) =>
        Task.FromResult(Db.Requests.Any(r => r.ResidentId == residentId));
}

internal sealed class FakeBuildingManagerRepository(FakeDatabase db)
    : FakeRepository<BuildingManager>(db, db.Managers), IBuildingManagerRepository
{
}

internal sealed class FakeMaintenanceRequestRepository(FakeDatabase db)
    : FakeRepository<MaintenanceRequest>(db, db.Requests), IMaintenanceRequestRepository
{
    public FilterCall? LastFilter { get; private set; }

    public Task<IReadOnlyList<MaintenanceRequest>> FilterAsync(
        RequestCategory? category = null,
        RequestPriority? priority = null,
        RequestStatus? status = null,
        string? searchText = null,
        CancellationToken ct = default)
    {
        LastFilter = new FilterCall(category, priority, status, searchText);
        return ListResult(Query().Where(r =>
            (category is null || r.Category == category)
            && (priority is null || r.Priority == priority)
            && (status is null || r.Status == status)
            && (searchText is null
                || r.Title.Contains(searchText, StringComparison.CurrentCultureIgnoreCase)
                || r.Description.Contains(searchText, StringComparison.CurrentCultureIgnoreCase))));
    }

    public Task<int> CountByStatusAsync(RequestStatus status, CancellationToken ct = default) =>
        Task.FromResult(Table.Count(r => r.Status == status));

    public Task<int> CountByPriorityAsync(RequestPriority priority, CancellationToken ct = default) =>
        Task.FromResult(Table.Count(r => r.Priority == priority));

    public sealed record FilterCall(
        RequestCategory? Category,
        RequestPriority? Priority,
        RequestStatus? Status,
        string? SearchText);
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCalls { get; private set; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        SaveCalls++;
        return Task.FromResult(1);
    }
}
