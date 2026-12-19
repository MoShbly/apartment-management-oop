using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.ValueObjects;
using ApartmentManagement.Infrastructure.Persistence;
using ApartmentManagement.Infrastructure.Repositories;
using ApartmentManagement.Infrastructure.Tests.Support;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Tests.Repositories;

public class ResidentRepositoryTests
{
    private static async Task<SqliteTestDatabase> CreateWithResidentsAsync()
    {
        var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        var a1 = await TestData.AddApartmentAsync(context, "A-1", 1, ApartmentStatus.Occupied);
        var c15 = await TestData.AddApartmentAsync(context, "C-15", 15, ApartmentStatus.Occupied);
        await TestData.AddResidentAsync(context, a1.Id, "Ahmet", "Yılmaz", "0555 000 00 01", "ahmet.yilmaz@example.com");
        await TestData.AddResidentAsync(context, a1.Id, "Ayşe", "Yılmaz", "0555 000 00 02");
        await TestData.AddResidentAsync(context, c15.Id, "Hüseyin", "Şahin", "0555 000 00 09", "huseyin.sahin@example.com");
        await TestData.AddResidentAsync(context, c15.Id, "İsmail", "Işık", "0555 000 00 10");
        return database;
    }

    [Fact]
    public async Task GetById_IncludesApartment()
    {
        using var database = await CreateWithResidentsAsync();
        await using var context = database.CreateContext();
        var id = await context.Residents.Where(r => r.FirstName == "Ahmet").Select(r => r.Id).SingleAsync();

        var resident = await new ResidentRepository(context).GetByIdAsync(id);

        Assert.NotNull(resident);
        Assert.NotNull(resident.Apartment);
        Assert.Equal("A-1", resident.Apartment.ApartmentNumber);
        Assert.Equal("Ahmet Yılmaz", resident.FullName);
    }

    [Fact]
    public async Task GetAll_OrdersByLastNameThenFirstName_AndIncludesApartment()
    {
        using var database = await CreateWithResidentsAsync();
        await using var context = database.CreateContext();

        var all = await new ResidentRepository(context).GetAllAsync();

        Assert.Equal(4, all.Count);
        Assert.All(all, r => Assert.NotNull(r.Apartment));
        Assert.Equal(["Işık", "Yılmaz", "Yılmaz", "Şahin"], all.Select(r => r.LastName));
        Assert.Equal("Ahmet", all[1].FirstName);
    }

    [Theory]
    [InlineData("Ahmet")]
    [InlineData("ahmet")]
    [InlineData("AHMET")]
    [InlineData("ahmet yil")]
    [InlineData("AHMET.YILMAZ@EXAMPLE")]
    public async Task Search_FindsByNameOrEmail_CaseInsensitive(string term)
    {
        using var database = await CreateWithResidentsAsync();
        await using var context = database.CreateContext();

        var result = await new ResidentRepository(context).SearchAsync(term);

        var resident = Assert.Single(result);
        Assert.Equal("Ahmet", resident.FirstName);
    }

    [Theory]
    [InlineData("şahin")]
    [InlineData("ŞAHİN")]
    [InlineData("sahin")]
    [InlineData("hüseyin")]
    [InlineData("HUSEYIN")]
    public async Task Search_IsTurkishCharacterInsensitive(string term)
    {
        using var database = await CreateWithResidentsAsync();
        await using var context = database.CreateContext();

        var result = await new ResidentRepository(context).SearchAsync(term);

        Assert.Equal("Hüseyin", Assert.Single(result).FirstName);
    }

    [Theory]
    [InlineData("ışık")]
    [InlineData("IŞIK")]
    [InlineData("isik")]
    [InlineData("ismail")]
    public async Task Search_HandlesDottedAndDotlessI(string term)
    {
        using var database = await CreateWithResidentsAsync();
        await using var context = database.CreateContext();

        var result = await new ResidentRepository(context).SearchAsync(term);

        Assert.Equal("İsmail", Assert.Single(result).FirstName);
    }

    [Fact]
    public async Task Search_ByPhoneDigits_IgnoresSpaces()
    {
        using var database = await CreateWithResidentsAsync();
        await using var context = database.CreateContext();

        var result = await new ResidentRepository(context).SearchAsync("000 00 09");

        Assert.Equal("Hüseyin", Assert.Single(result).FirstName);
    }

    [Fact]
    public async Task Search_BlankTerm_ReturnsAll_UnknownTerm_ReturnsEmpty()
    {
        using var database = await CreateWithResidentsAsync();
        await using var context = database.CreateContext();
        var repository = new ResidentRepository(context);

        Assert.Equal(4, (await repository.SearchAsync(" ")).Count);
        Assert.Empty(await repository.SearchAsync("Zzz"));
    }

    [Fact]
    public async Task GetByApartment_ReturnsOnlyThatApartmentsResidents()
    {
        using var database = await CreateWithResidentsAsync();
        await using var context = database.CreateContext();
        var c15Id = await context.Apartments.Where(a => a.ApartmentNumber == "C-15").Select(a => a.Id).SingleAsync();

        var result = await new ResidentRepository(context).GetByApartmentAsync(c15Id);

        Assert.Equal(2, result.Count);
        Assert.All(result, r => Assert.Equal(c15Id, r.ApartmentId));
    }

    [Fact]
    public async Task Update_ContactInfoAndMove_ArePersisted()
    {
        using var database = await CreateWithResidentsAsync();
        int id;
        int c15Id;
        await using (var context = database.CreateContext())
        {
            c15Id = await context.Apartments.Where(a => a.ApartmentNumber == "C-15").Select(a => a.Id).SingleAsync();
            var repository = new ResidentRepository(context);
            var resident = (await repository.SearchAsync("Ayşe")).Single();
            id = resident.Id;
            resident.UpdateContactInfo(PhoneNumber.Create("0555 000 55 55"), "ayse@example.com");
            resident.AssignToApartment(c15Id);
            repository.Update(resident);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        var loaded = (await new ResidentRepository(verify).GetByIdAsync(id))!;
        Assert.Equal("05550005555", loaded.PhoneNumber.Value);
        Assert.Equal("ayse@example.com", loaded.Email);
        Assert.Equal("C-15", loaded.Apartment!.ApartmentNumber);
    }

    [Fact]
    public async Task Remove_ResidentWithoutRequests_DeletesIt()
    {
        using var database = await CreateWithResidentsAsync();
        await using (var context = database.CreateContext())
        {
            var repository = new ResidentRepository(context);
            repository.Remove((await repository.SearchAsync("Ayşe")).Single());
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        Assert.Equal(3, await new ResidentRepository(verify).CountAsync());
    }

    [Fact]
    public async Task ResidentWithRequests_HasRequests_AndCannotBeDeleted()
    {
        using var database = await CreateWithResidentsAsync();
        int residentId;
        await using (var context = database.CreateContext())
        {
            var resident = await context.Residents.SingleAsync(r => r.FirstName == "Ahmet");
            residentId = resident.Id;
            await TestData.AddRequestAsync(context, resident);
        }

        await using (var context = database.CreateContext())
        {
            var repository = new ResidentRepository(context);
            Assert.True(await repository.HasRequestsAsync(residentId));

            var resident = await context.Residents.FindAsync(residentId);
            repository.Remove(resident!);
            var ex = await Assert.ThrowsAsync<DatabaseOperationException>(() => new UnitOfWork(context).SaveChangesAsync());
            Assert.Equal(DatabaseErrorKind.ForeignKeyConstraint, ex.Kind);
        }
    }

    [Fact]
    public async Task AddingResident_ToUnknownApartment_FailsWithForeignKeyError()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        await new ResidentRepository(context).AddAsync(
            new Domain.Entities.Resident("Ali", "Demir", PhoneNumber.Create("0555 000 00 05"), 999));

        var ex = await Assert.ThrowsAsync<DatabaseOperationException>(() => new UnitOfWork(context).SaveChangesAsync());
        Assert.Equal(DatabaseErrorKind.ForeignKeyConstraint, ex.Kind);
    }

    [Fact]
    public async Task DeletingResident_WhoseRequestsAreTracked_ThrowsForeignKeyError()
    {
        using var database = await CreateWithResidentsAsync();
        await using (var context = database.CreateContext())
        {
            var resident = await context.Residents.SingleAsync(r => r.FirstName == "Ahmet");
            await TestData.AddRequestAsync(context, resident);
        }

        await using var work = database.CreateContext();
        var requests = await new MaintenanceRequestRepository(work).GetAllAsync();
        new ResidentRepository(work).Remove(requests[0].Resident!);

        var ex = await Assert.ThrowsAsync<DatabaseOperationException>(() => new UnitOfWork(work).SaveChangesAsync());
        Assert.Equal(DatabaseErrorKind.ForeignKeyConstraint, ex.Kind);
    }
}