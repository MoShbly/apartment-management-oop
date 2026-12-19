using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Infrastructure.Persistence.Seed;
using ApartmentManagement.Infrastructure.Tests.Support;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Tests.Persistence;

public class DbSeederTests
{
    [Fact]
    public async Task Seed_OnEmptyDatabase_AddsExpectedCounts()
    {
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            Assert.True(await DbSeeder.SeedAsync(context));
        }

        await using var verify = database.CreateContext();
        Assert.Equal(8, await verify.Apartments.CountAsync());
        Assert.Equal(10, await verify.Residents.CountAsync());
        Assert.Equal(1, await verify.BuildingManagers.CountAsync());
        Assert.Equal(11, await verify.People.CountAsync());
        Assert.Equal(12, await verify.MaintenanceRequests.CountAsync());
    }

    [Fact]
    public async Task Seed_RunTwice_DoesNotDuplicate()
    {
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            await DbSeeder.SeedAsync(context);
        }

        await using (var context = database.CreateContext())
        {
            Assert.False(await DbSeeder.SeedAsync(context));
        }

        await using var verify = database.CreateContext();
        Assert.Equal(8, await verify.Apartments.CountAsync());
        Assert.Equal(11, await verify.People.CountAsync());
        Assert.Equal(12, await verify.MaintenanceRequests.CountAsync());
    }

    [Fact]
    public async Task Seed_CoversAllCategoriesPrioritiesAndStatuses()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        await DbSeeder.SeedAsync(context);

        var requests = await context.MaintenanceRequests.ToListAsync();

        Assert.Equal(Enum.GetValues<RequestCategory>().Order(), requests.Select(r => r.Category).Distinct().Order());
        Assert.Equal(Enum.GetValues<RequestPriority>().Order(), requests.Select(r => r.Priority).Distinct().Order());
        Assert.Equal(Enum.GetValues<RequestStatus>().Order(), requests.Select(r => r.Status).Distinct().Order());
        Assert.Contains(requests, r => r.Description == "15. katta asansör çalışmıyor ve kapısı açılmıyor.");
        Assert.True(requests.Count(r => r.AiSuggestedCategory.HasValue) >= 2);
        Assert.Contains(requests, r => r.IsAiSuggestionOverridden);
    }

    [Fact]
    public async Task Seed_ApartmentStatusIsConsistentWithResidents()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        await DbSeeder.SeedAsync(context);

        var apartments = await context.Apartments.Include(a => a.Residents).ToListAsync();

        Assert.All(apartments.Where(a => a.Residents.Count > 0),
            a => Assert.Equal(ApartmentStatus.Occupied, a.Status));
        Assert.All(apartments.Where(a => a.Status == ApartmentStatus.Occupied),
            a => Assert.NotEmpty(a.Residents));
        Assert.Contains(apartments, a => a.Status == ApartmentStatus.Vacant);
        Assert.Contains(apartments, a => a.Status == ApartmentStatus.UnderMaintenance);
        Assert.True(apartments.Select(a => a.Floor).Distinct().Count() >= 3);
    }

    [Fact]
    public async Task Seed_RequestApartmentMatchesResidentApartment_AndUsesFakeContactData()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        await DbSeeder.SeedAsync(context);

        var requests = await context.MaintenanceRequests.Include(r => r.Resident).ToListAsync();
        var people = await context.People.ToListAsync();

        Assert.All(requests, r => Assert.Equal(r.Resident!.ApartmentId, r.ApartmentId));
        Assert.All(people, p => Assert.StartsWith("0555000", p.PhoneNumber.Value, StringComparison.Ordinal));
        Assert.All(people.Where(p => p.Email is not null),
            p => Assert.EndsWith("@example.com", p.Email, StringComparison.Ordinal));
    }

    [Fact]
    public async Task SeedAsync_WhenOnlyBuildingManagerRemains_DoesNotReseed()
    {
        // Regresyon (QA M1): tüm daireler silinse bile yönetici kaydı kaldığı için örnek veri tekrar eklenmemeli.
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            await DbSeeder.SeedAsync(context);
            context.MaintenanceRequests.RemoveRange(context.MaintenanceRequests);
            context.Residents.RemoveRange(context.Residents);
            await context.SaveChangesAsync();
            context.Apartments.RemoveRange(context.Apartments);
            await context.SaveChangesAsync();
        }

        await using (var context = database.CreateContext())
        {
            Assert.False(await DbSeeder.SeedAsync(context));
        }

        await using var verify = database.CreateContext();
        Assert.Equal(0, await verify.Apartments.CountAsync());
        Assert.Equal(1, await verify.BuildingManagers.CountAsync());
    }
}
