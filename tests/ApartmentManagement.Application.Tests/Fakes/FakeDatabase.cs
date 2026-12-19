using System.Reflection;

using ApartmentManagement.Domain.Entities;

namespace ApartmentManagement.Application.Tests.Fakes;

/// <summary>
/// Testler için bellek içi "veritabanı". Id ve navigasyon özellikleri Domain'de private/protected set
/// olduğu için (kapsülleme) yansıma (reflection) ile atanır — EF Core'un yaptığını taklit eder.
/// </summary>
internal sealed class FakeDatabase
{
    private int _nextId = 1;

    public List<Apartment> Apartments { get; } = [];

    public List<Resident> Residents { get; } = [];

    public List<BuildingManager> Managers { get; } = [];

    public List<MaintenanceRequest> Requests { get; } = [];

    public void Add<T>(List<T> table, T entity)
        where T : BaseEntity
    {
        if (entity.Id == 0)
        {
            SetProperty(entity, typeof(BaseEntity), nameof(BaseEntity.Id), _nextId++);
        }

        table.Add(entity);
    }

    /// <summary>EF Core'daki Include(...) davranışı: navigasyon özelliklerini doldurur.</summary>
    public void LoadNavigations()
    {
        foreach (var resident in Residents)
        {
            SetProperty(resident, typeof(Resident), nameof(Resident.Apartment), FindApartment(resident.ApartmentId));
        }

        foreach (var request in Requests)
        {
            SetProperty(request, typeof(MaintenanceRequest), nameof(MaintenanceRequest.Resident),
                Residents.FirstOrDefault(r => r.Id == request.ResidentId));
            SetProperty(request, typeof(MaintenanceRequest), nameof(MaintenanceRequest.Apartment),
                FindApartment(request.ApartmentId));
        }
    }

    public static void SetProperty(object target, Type declaringType, string propertyName, object? value)
    {
        var property = declaringType.GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException($"Property not found: {propertyName}");
        property.SetValue(target, value);
    }

    private Apartment? FindApartment(int id) => Apartments.FirstOrDefault(a => a.Id == id);
}
