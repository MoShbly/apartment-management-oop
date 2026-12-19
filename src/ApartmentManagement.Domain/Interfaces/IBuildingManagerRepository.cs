using ApartmentManagement.Domain.Entities;

namespace ApartmentManagement.Domain.Interfaces;

/// <summary>Bina yöneticisi deposu (çoğunlukla okuma amaçlı).</summary>
public interface IBuildingManagerRepository : IRepository<BuildingManager>
{
}
