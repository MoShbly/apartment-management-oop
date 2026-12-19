using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.ValueObjects;
using ApartmentManagement.Infrastructure.Tests.Support;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Tests.Persistence;

public class MappingTests
{
    [Fact]
    public async Task Tph_StoresResidentsAndManagersInPeopleTable_WithDiscriminator()
    {
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context);
            await TestData.AddResidentAsync(context, apartment.Id);
            context.BuildingManagers.Add(new BuildingManager(
                "Murat", "Öztürk", PhoneNumber.Create("0555 000 00 99"), "Site Yöneticisi"));
            await context.SaveChangesAsync();
        }

        Assert.Equal(2L, database.Scalar("SELECT COUNT(*) FROM People"));
        Assert.Equal(1L, database.Scalar("SELECT COUNT(*) FROM People WHERE PersonType = 'Resident'"));
        Assert.Equal(1L, database.Scalar("SELECT COUNT(*) FROM People WHERE PersonType = 'BuildingManager'"));
    }

    [Fact]
    public async Task Tph_PolymorphicQueryOverPeople_ReturnsConcreteTypes()
    {
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context);
            await TestData.AddResidentAsync(context, apartment.Id);
            context.BuildingManagers.Add(new BuildingManager(
                "Murat", "Öztürk", PhoneNumber.Create("0555 000 00 99"), "Site Yöneticisi", null, "Örnek Yönetim"));
            await context.SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        List<Person> people = await verify.People.OrderBy(p => p.Id).ToListAsync();

        Assert.IsType<Resident>(people[0]);
        var manager = Assert.IsType<BuildingManager>(people[1]);
        Assert.Equal("Örnek Yönetim", manager.CompanyName);
        Assert.Equal(["Daire Sakini", "Bina Yöneticisi"], people.Select(p => p.GetRoleDescription()));
    }

    [Fact]
    public async Task PhoneNumber_IsStoredNormalized_AndRoundTripsAsValueObject()
    {
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context);
            await TestData.AddResidentAsync(context, apartment.Id, phone: "+90 (555) 000-12-34");
        }

        Assert.Equal("05550001234", database.Scalar("SELECT PhoneNumber FROM People"));

        await using var verify = database.CreateContext();
        var resident = await verify.Residents.SingleAsync();
        Assert.Equal(PhoneNumber.Create("0555 000 12 34"), resident.PhoneNumber);
    }

    [Fact]
    public async Task Enums_AreStoredAsReadableStrings()
    {
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context, status: ApartmentStatus.UnderMaintenance);
            var resident = await TestData.AddResidentAsync(context, apartment.Id);
            var request = await TestData.AddRequestAsync(
                context, resident, aiCategory: RequestCategory.Plumbing, aiConfidence: 0.4f);
            request.ChangeStatus(RequestStatus.InProgress);
            await context.SaveChangesAsync();
        }

        Assert.Equal("UnderMaintenance", database.Scalar("SELECT Status FROM Apartments"));
        Assert.Equal("Elevator", database.Scalar("SELECT Category FROM MaintenanceRequests"));
        Assert.Equal("High", database.Scalar("SELECT Priority FROM MaintenanceRequests"));
        Assert.Equal("InProgress", database.Scalar("SELECT Status FROM MaintenanceRequests"));
        Assert.Equal("Plumbing", database.Scalar("SELECT AiSuggestedCategory FROM MaintenanceRequests"));
    }

    [Fact]
    public async Task MaintenanceRequest_RoundTripsAllFields_WithUtcDates()
    {
        using var database = SqliteTestDatabase.Create();
        int id;
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context);
            var resident = await TestData.AddResidentAsync(context, apartment.Id);
            var request = await TestData.AddRequestAsync(
                context, resident, category: RequestCategory.Security, aiCategory: RequestCategory.Other, aiConfidence: 0.42f);
            request.ChangeStatus(RequestStatus.InProgress);
            await context.SaveChangesAsync();
            id = request.Id;
        }

        await using var verify = database.CreateContext();
        var loaded = await verify.MaintenanceRequests.SingleAsync(r => r.Id == id);

        Assert.Equal(RequestStatus.InProgress, loaded.Status);
        Assert.Equal(RequestCategory.Other, loaded.AiSuggestedCategory);
        Assert.Equal(0.42f, loaded.AiConfidence!.Value, 3);
        Assert.True(loaded.IsAiSuggestionOverridden);
        Assert.Equal(DateTimeKind.Utc, loaded.CreatedAt.Kind);
        Assert.NotNull(loaded.UpdatedAt);
        Assert.Equal(DateTimeKind.Utc, loaded.UpdatedAt!.Value.Kind);
    }

    [Fact]
    public async Task Apartment_ResidentsCollection_IsLoadedThroughBackingField()
    {
        using var database = SqliteTestDatabase.Create();
        int apartmentId;
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context);
            apartmentId = apartment.Id;
            await TestData.AddResidentAsync(context, apartment.Id, "Ahmet");
            await TestData.AddResidentAsync(context, apartment.Id, "Ayşe", phone: "0555 000 00 02");
        }

        await using var verify = database.CreateContext();
        var loaded = await verify.Apartments.Include(a => a.Residents).SingleAsync(a => a.Id == apartmentId);

        Assert.Equal(2, loaded.Residents.Count);
    }

    [Theory]
    [InlineData("People", "FullName")]
    [InlineData("MaintenanceRequests", "IsOpen")]
    [InlineData("MaintenanceRequests", "IsAiSuggestionOverridden")]
    public void ComputedProperties_HaveNoColumns(string table, string column)
    {
        using var database = SqliteTestDatabase.Create();

        var count = database.Scalar($"SELECT COUNT(*) FROM pragma_table_info('{table}') WHERE name = '{column}'");

        Assert.Equal(0L, count);
    }
}