using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.ValueObjects;
using ApartmentManagement.Infrastructure.Repositories;
using ApartmentManagement.Infrastructure.Tests.Support;

namespace ApartmentManagement.Infrastructure.Tests.Repositories;

public class BuildingManagerRepositoryTests
{
    [Fact]
    public async Task AddGetUpdateRemove_Works_AndResidentsAreNotReturned()
    {
        using var database = SqliteTestDatabase.Create();
        int id;
        await using (var context = database.CreateContext())
        {
            var apartment = await TestData.AddApartmentAsync(context);
            await TestData.AddResidentAsync(context, apartment.Id);
            var repository = new BuildingManagerRepository(context);
            var manager = new BuildingManager("Murat", "Öztürk", PhoneNumber.Create("0555 000 00 99"),
                "Site Yöneticisi", "yonetim@example.com");
            await repository.AddAsync(manager);
            await new UnitOfWork(context).SaveChangesAsync();
            id = manager.Id;
        }

        await using (var context = database.CreateContext())
        {
            var repository = new BuildingManagerRepository(context);
            var all = await repository.GetAllAsync();
            var manager = Assert.Single(all);
            Assert.Equal(1, await repository.CountAsync());
            Assert.Equal("Site Yöneticisi", manager.Title);

            manager.UpdateManagementInfo("Apartman Yöneticisi", "Örnek Yönetim");
            repository.Update(manager);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using (var context = database.CreateContext())
        {
            var repository = new BuildingManagerRepository(context);
            var manager = (await repository.GetByIdAsync(id))!;
            Assert.Equal("Apartman Yöneticisi", manager.Title);
            Assert.Equal("Örnek Yönetim", manager.CompanyName);
            repository.Remove(manager);
            await new UnitOfWork(context).SaveChangesAsync();
            Assert.Equal(0, await repository.CountAsync());
        }
    }
}