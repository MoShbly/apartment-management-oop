using ApartmentManagement.Domain.Entities;

namespace ApartmentManagement.Domain.Tests.Entities;

/// <summary>Polimorfizm: aynı List&lt;Person&gt; içindeki nesneler kendi GetRoleDescription() sürümünü çalıştırır.</summary>
public class PolymorphismTests
{
    [Fact]
    public void GetRoleDescription_IsResolvedByRuntimeType()
    {
        List<Person> directory = [TestData.Resident(), TestData.Manager()];

        var roles = directory.Select(p => p.GetRoleDescription()).ToList();

        Assert.Equal(["Daire Sakini", "Bina Yöneticisi"], roles);
    }

    [Fact]
    public void ToString_UsesOverriddenRoleDescription()
    {
        Person resident = TestData.Resident();
        Person manager = TestData.Manager();

        Assert.Equal("Ayşe Yılmaz (Daire Sakini)", resident.ToString());
        Assert.Equal("Mehmet Kaya (Bina Yöneticisi)", manager.ToString());
    }

    [Fact]
    public void Entities_ShareBaseEntityHierarchy()
    {
        Assert.True(typeof(BaseEntity).IsAbstract);
        Assert.True(typeof(Person).IsAbstract);
        Assert.True(typeof(Person).IsAssignableFrom(typeof(Resident)));
        Assert.True(typeof(Person).IsAssignableFrom(typeof(BuildingManager)));
        Assert.True(typeof(BaseEntity).IsAssignableFrom(typeof(Apartment)));
        Assert.True(typeof(BaseEntity).IsAssignableFrom(typeof(MaintenanceRequest)));
    }
}
