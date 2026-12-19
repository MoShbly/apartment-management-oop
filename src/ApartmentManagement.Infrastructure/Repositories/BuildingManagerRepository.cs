using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Infrastructure.Persistence.Context;

namespace ApartmentManagement.Infrastructure.Repositories;

/// <summary>Bina yöneticisi deposu; ortak davranışın tamamı <see cref="Repository{T}"/> sınıfından gelir.</summary>
public class BuildingManagerRepository : Repository<BuildingManager>, IBuildingManagerRepository
{
    public BuildingManagerRepository(AppDbContext context)
        : base(context)
    {
    }

    protected override IQueryable<BuildingManager> ApplyDefaultOrder(IQueryable<BuildingManager> query) =>
        query.OrderBy(m => m.LastName).ThenBy(m => m.FirstName).ThenBy(m => m.Id);
}