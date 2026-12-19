using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;
using ApartmentManagement.Infrastructure.Persistence;
using ApartmentManagement.Infrastructure.Repositories;
using ApartmentManagement.Infrastructure.Tests.Support;

namespace ApartmentManagement.Infrastructure.Tests.Repositories;

public class ApartmentRepositoryTests
{
    [Fact]
    public async Task Add_Then_GetById_ReturnsSavedApartment()
    {
        using var database = SqliteTestDatabase.Create();
        int id;
        await using (var context = database.CreateContext())
        {
            var repository = new ApartmentRepository(context);
            var apartment = new Apartment(" b-7 ", 4);
            await repository.AddAsync(apartment);
            await new UnitOfWork(context).SaveChangesAsync();
            id = apartment.Id;
        }

        await using var verify = database.CreateContext();
        var loaded = await new ApartmentRepository(verify).GetByIdAsync(id);

        Assert.NotNull(loaded);
        Assert.Equal("B-7", loaded.ApartmentNumber);
        Assert.Equal(4, loaded.Floor);
        Assert.Equal(ApartmentStatus.Vacant, loaded.Status);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();

        Assert.Null(await new ApartmentRepository(context).GetByIdAsync(999));
    }

    [Fact]
    public async Task GetAll_OrdersByFloorThenNumber_AndIncludesResidents()
    {
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            await TestData.AddApartmentAsync(context, "C-2", 2);
            await TestData.AddApartmentAsync(context, "B-1", 1);
            var a1 = await TestData.AddApartmentAsync(context, "A-1", 1, ApartmentStatus.Occupied);
            await TestData.AddResidentAsync(context, a1.Id);
        }

        await using var verify = database.CreateContext();
        var all = await new ApartmentRepository(verify).GetAllAsync();

        Assert.Equal(["A-1", "B-1", "C-2"], all.Select(a => a.ApartmentNumber));
        Assert.Single(all[0].Residents);
    }

    [Fact]
    public async Task Update_TrackedEntity_PersistsChanges()
    {
        using var database = SqliteTestDatabase.Create();
        int id;
        await using (var context = database.CreateContext())
        {
            id = (await TestData.AddApartmentAsync(context, "A-1", 1)).Id;
        }

        await using (var context = database.CreateContext())
        {
            var repository = new ApartmentRepository(context);
            var apartment = (await repository.GetByIdAsync(id))!;
            apartment.UpdateDetails("A-10", 5);
            apartment.ChangeStatus(ApartmentStatus.UnderMaintenance);
            repository.Update(apartment);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        var loaded = (await new ApartmentRepository(verify).GetByIdAsync(id))!;
        Assert.Equal("A-10", loaded.ApartmentNumber);
        Assert.Equal(5, loaded.Floor);
        Assert.Equal(ApartmentStatus.UnderMaintenance, loaded.Status);
    }

    [Fact]
    public async Task Remove_ApartmentWithoutResidents_DeletesIt()
    {
        using var database = SqliteTestDatabase.Create();
        int id;
        await using (var context = database.CreateContext())
        {
            id = (await TestData.AddApartmentAsync(context)).Id;
        }

        await using (var context = database.CreateContext())
        {
            var repository = new ApartmentRepository(context);
            repository.Remove((await repository.GetByIdAsync(id))!);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        Assert.Equal(0, await new ApartmentRepository(verify).CountAsync());
    }

    [Fact]
    public async Task Count_ReturnsNumberOfApartments()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        await TestData.AddApartmentAsync(context, "A-1");
        await TestData.AddApartmentAsync(context, "A-2");

        Assert.Equal(2, await new ApartmentRepository(context).CountAsync());
    }

    [Fact]
    public async Task DuplicateApartmentNumber_ThrowsUniqueConstraintError()
    {
        using var database = SqliteTestDatabase.Create();
        await using (var context = database.CreateContext())
        {
            await TestData.AddApartmentAsync(context, "A-1");
        }

        await using var second = database.CreateContext();
        await new ApartmentRepository(second).AddAsync(new Apartment("a-1", 2));

        var ex = await Assert.ThrowsAsync<DatabaseOperationException>(() => new UnitOfWork(second).SaveChangesAsync());
        Assert.Equal(DatabaseErrorKind.UniqueConstraint, ex.Kind);
        Assert.IsAssignableFrom<DomainException>(ex);
        Assert.NotNull(ex.InnerException);
        Assert.DoesNotContain("SQLite", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DeletingApartmentWithResidents_IsRestrictedByForeignKey()
    {
        using var database = SqliteTestDatabase.Create();
        int id;
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context, status: ApartmentStatus.Occupied);
            await TestData.AddResidentAsync(context, apartment.Id);
            id = apartment.Id;
        }

        // Sakinler bu bağlamda izlenmiyor: kısıtı veritabanının kendisi uygular.
        await using (var context = database.CreateContext())
        {
            var apartment = await context.Apartments.FindAsync(id);
            new ApartmentRepository(context).Remove(apartment!);

            var ex = await Assert.ThrowsAsync<DatabaseOperationException>(() => new UnitOfWork(context).SaveChangesAsync());
            Assert.Equal(DatabaseErrorKind.ForeignKeyConstraint, ex.Kind);
            Assert.Equal(DatabaseOperationException.ForeignKeyMessage, ex.Message);
        }

        await using var verify = database.CreateContext();
        Assert.Equal(1, await new ApartmentRepository(verify).CountAsync());
    }

    [Theory]
    [InlineData("A-1", null, true)]
    [InlineData(" a-1 ", null, true)]
    [InlineData("A-2", null, false)]
    public async Task ExistsByNumber_IsCaseAndWhitespaceInsensitive(string number, int? excludeId, bool expected)
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        await TestData.AddApartmentAsync(context, "A-1");

        Assert.Equal(expected, await new ApartmentRepository(context).ExistsByNumberAsync(number, excludeId));
    }

    [Fact]
    public async Task ExistsByNumber_ExcludesOwnIdWhenUpdating()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        var apartment = await TestData.AddApartmentAsync(context, "A-1");
        var repository = new ApartmentRepository(context);

        Assert.False(await repository.ExistsByNumberAsync("A-1", apartment.Id));
        Assert.True(await repository.ExistsByNumberAsync("A-1", apartment.Id + 100));
    }

    [Fact]
    public async Task SearchByNumber_IsCaseInsensitive_AndBlankReturnsAll()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        await TestData.AddApartmentAsync(context, "A-1");
        await TestData.AddApartmentAsync(context, "A-2");
        await TestData.AddApartmentAsync(context, "B-1");
        var repository = new ApartmentRepository(context);

        Assert.Equal(["A-1", "A-2"], (await repository.SearchByNumberAsync("a-")).Select(a => a.ApartmentNumber));
        Assert.Equal(3, (await repository.SearchByNumberAsync("  ")).Count);
    }

    [Fact]
    public async Task HasResidents_And_HasRequests_ReflectRelatedRows()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        var empty = await TestData.AddApartmentAsync(context, "A-1");
        var occupied = await TestData.AddApartmentAsync(context, "A-2", status: ApartmentStatus.Occupied);
        var resident = await TestData.AddResidentAsync(context, occupied.Id);
        await TestData.AddRequestAsync(context, resident);
        var repository = new ApartmentRepository(context);

        Assert.False(await repository.HasResidentsAsync(empty.Id));
        Assert.False(await repository.HasRequestsAsync(empty.Id));
        Assert.True(await repository.HasResidentsAsync(occupied.Id));
        Assert.True(await repository.HasRequestsAsync(occupied.Id));
    }

    [Fact]
    public async Task DeletingApartment_WhoseResidentsAreTracked_ThrowsForeignKeyError()
    {
        using var database = SqliteTestDatabase.Create();
        int id;
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context, status: ApartmentStatus.Occupied);
            await TestData.AddResidentAsync(context, apartment.Id);
            id = apartment.Id;
        }

        // GetByIdAsync sakinleri de yükler: EF Core silmeyi veritabanına gitmeden engeller.
        await using (var context = database.CreateContext())
        {
            var repository = new ApartmentRepository(context);
            repository.Remove((await repository.GetByIdAsync(id))!);

            var ex = await Assert.ThrowsAsync<DatabaseOperationException>(() => new UnitOfWork(context).SaveChangesAsync());
            Assert.Equal(DatabaseErrorKind.ForeignKeyConstraint, ex.Kind);
            Assert.IsType<InvalidOperationException>(ex.InnerException);
        }

        await using var verify = database.CreateContext();
        Assert.Equal(1, await new ApartmentRepository(verify).CountAsync());
    }

    [Fact]
    public async Task AfterFailedSave_FailedChangesAreDiscarded_AndNextSaveSucceeds()
    {
        using var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        await TestData.AddApartmentAsync(context, "A-1");
        var repository = new ApartmentRepository(context);
        var unitOfWork = new UnitOfWork(context);

        await repository.AddAsync(new Apartment("A-1", 2));
        await Assert.ThrowsAsync<DatabaseOperationException>(() => unitOfWork.SaveChangesAsync());

        await repository.AddAsync(new Apartment("A-2", 2));
        await unitOfWork.SaveChangesAsync();

        Assert.Equal(["A-1", "A-2"], (await repository.GetAllAsync()).Select(a => a.ApartmentNumber).Order());
    }
}