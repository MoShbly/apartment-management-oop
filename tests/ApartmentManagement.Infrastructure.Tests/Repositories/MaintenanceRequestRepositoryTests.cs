using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Infrastructure.Repositories;
using ApartmentManagement.Infrastructure.Tests.Support;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Tests.Repositories;

public class MaintenanceRequestRepositoryTests
{
    private static readonly DateTime BaseTime = new(2026, 1, 10, 9, 0, 0, DateTimeKind.Utc);

    /// <summary>4 talep: farklı kategori, öncelik, durum ve tarih.</summary>
    private static async Task<SqliteTestDatabase> CreateWithRequestsAsync()
    {
        var database = SqliteTestDatabase.Create();
        await using var context = database.CreateContext();
        var apartment = await TestData.AddApartmentAsync(context, "C-15", 15, ApartmentStatus.Occupied);
        var resident = await TestData.AddResidentAsync(context, apartment.Id, "Hüseyin", "Şahin");

        await TestData.AddRequestAsync(context, resident, "Asansör çalışmıyor",
            "15. katta asansör çalışmıyor ve kapısı açılmıyor.", RequestCategory.Elevator, RequestPriority.High,
            BaseTime.AddDays(3), RequestCategory.Elevator, 0.9f);
        var electrical = await TestData.AddRequestAsync(context, resident, "Elektrik kesintisi",
            "Salondaki prizlerde elektrik yok.", RequestCategory.Electrical, RequestPriority.High, BaseTime.AddDays(1));
        var plumbing = await TestData.AddRequestAsync(context, resident, "Musluk damlatıyor",
            "Banyodaki musluk sürekli damlatıyor.", RequestCategory.Plumbing, RequestPriority.Medium, BaseTime.AddDays(2));
        await TestData.AddRequestAsync(context, resident, "Merdiven temizliği",
            "Merdivenler ŞİMDİ çok kirli.", RequestCategory.Cleaning, RequestPriority.Low, BaseTime);

        electrical.ChangeStatus(RequestStatus.InProgress);
        plumbing.ChangeStatus(RequestStatus.InProgress);
        plumbing.ChangeStatus(RequestStatus.Completed);
        await context.SaveChangesAsync();
        return database;
    }

    [Fact]
    public async Task GetAll_OrdersByCreatedAtDescending_AndIncludesNavigations()
    {
        using var database = await CreateWithRequestsAsync();
        await using var context = database.CreateContext();

        var all = await new MaintenanceRequestRepository(context).GetAllAsync();

        Assert.Equal(
            ["Asansör çalışmıyor", "Musluk damlatıyor", "Elektrik kesintisi", "Merdiven temizliği"],
            all.Select(r => r.Title));
        Assert.All(all, r =>
        {
            Assert.Equal("Hüseyin Şahin", r.Resident!.FullName);
            Assert.Equal("C-15", r.Apartment!.ApartmentNumber);
        });
    }

    [Fact]
    public async Task GetById_IncludesResidentAndApartment()
    {
        using var database = await CreateWithRequestsAsync();
        await using var context = database.CreateContext();
        var id = await context.MaintenanceRequests.Select(r => r.Id).FirstAsync();

        var request = await new MaintenanceRequestRepository(context).GetByIdAsync(id);

        Assert.NotNull(request?.Resident);
        Assert.NotNull(request.Apartment);
    }

    [Theory]
    [InlineData(RequestCategory.Elevator, 1)]
    [InlineData(RequestCategory.Security, 0)]
    public async Task Filter_ByCategory(RequestCategory category, int expected)
    {
        using var database = await CreateWithRequestsAsync();
        await using var context = database.CreateContext();

        var result = await new MaintenanceRequestRepository(context).FilterAsync(category: category);

        Assert.Equal(expected, result.Count);
        Assert.All(result, r => Assert.Equal(category, r.Category));
    }

    [Fact]
    public async Task Filter_ByPriorityAndStatus_Combined()
    {
        using var database = await CreateWithRequestsAsync();
        await using var context = database.CreateContext();
        var repository = new MaintenanceRequestRepository(context);

        var highPending = await repository.FilterAsync(priority: RequestPriority.High, status: RequestStatus.Pending);
        var completed = await repository.FilterAsync(status: RequestStatus.Completed);

        Assert.Equal("Asansör çalışmıyor", Assert.Single(highPending).Title);
        Assert.Equal("Musluk damlatıyor", Assert.Single(completed).Title);
    }

    [Fact]
    public async Task Filter_NoCriteria_ReturnsAll()
    {
        using var database = await CreateWithRequestsAsync();
        await using var context = database.CreateContext();

        Assert.Equal(4, (await new MaintenanceRequestRepository(context).FilterAsync()).Count);
    }

    [Theory]
    [InlineData("asansör", "Asansör çalışmıyor")]
    [InlineData("ASANSÖR", "Asansör çalışmıyor")]
    [InlineData("asansor", "Asansör çalışmıyor")]
    [InlineData("şimdi", "Merdiven temizliği")]
    [InlineData("prizlerde", "Elektrik kesintisi")]
    public async Task Filter_BySearchText_InTitleOrDescription_IsCaseInsensitive(string text, string expectedTitle)
    {
        using var database = await CreateWithRequestsAsync();
        await using var context = database.CreateContext();

        var result = await new MaintenanceRequestRepository(context).FilterAsync(searchText: text);

        Assert.Equal(expectedTitle, Assert.Single(result).Title);
    }

    [Fact]
    public async Task Filter_SearchTextCombinedWithCategory()
    {
        using var database = await CreateWithRequestsAsync();
        await using var context = database.CreateContext();

        var result = await new MaintenanceRequestRepository(context)
            .FilterAsync(category: RequestCategory.Plumbing, searchText: "asansör");

        Assert.Empty(result);
    }

    [Fact]
    public async Task CountByStatus_And_CountByPriority()
    {
        using var database = await CreateWithRequestsAsync();
        await using var context = database.CreateContext();
        var repository = new MaintenanceRequestRepository(context);

        Assert.Equal(2, await repository.CountByStatusAsync(RequestStatus.Pending));
        Assert.Equal(1, await repository.CountByStatusAsync(RequestStatus.InProgress));
        Assert.Equal(1, await repository.CountByStatusAsync(RequestStatus.Completed));
        Assert.Equal(0, await repository.CountByStatusAsync(RequestStatus.Cancelled));
        Assert.Equal(2, await repository.CountByPriorityAsync(RequestPriority.High));
        Assert.Equal(1, await repository.CountByPriorityAsync(RequestPriority.Low));
        Assert.Equal(4, await repository.CountAsync());
    }

    [Fact]
    public async Task AddUpdateRemove_ThroughRepositoryAndUnitOfWork()
    {
        using var database = await CreateWithRequestsAsync();
        int id;
        await using (var context = database.CreateContext())
        {
            var resident = await context.Residents.FirstAsync();
            var repository = new MaintenanceRequestRepository(context);
            var request = new MaintenanceRequest("Kamera arızası", "Giriş kamerası görüntü vermiyor.",
                RequestCategory.Security, RequestPriority.Medium, resident.Id, resident.ApartmentId);
            await repository.AddAsync(request);
            await new UnitOfWork(context).SaveChangesAsync();
            id = request.Id;
        }

        await using (var context = database.CreateContext())
        {
            var repository = new MaintenanceRequestRepository(context);
            var request = (await repository.GetByIdAsync(id))!;
            request.UpdateDetails("Kamera arızası", "Giriş kamerası hiç görüntü vermiyor.",
                RequestCategory.Security, RequestPriority.High);
            request.RecordAiSuggestion(RequestCategory.Security, 0.88f);
            repository.Update(request);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using (var context = database.CreateContext())
        {
            var repository = new MaintenanceRequestRepository(context);
            var request = (await repository.GetByIdAsync(id))!;
            Assert.Equal(RequestPriority.High, request.Priority);
            Assert.Equal(RequestCategory.Security, request.AiSuggestedCategory);
            Assert.False(request.IsAiSuggestionOverridden);
            repository.Remove(request);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        Assert.Null(await new MaintenanceRequestRepository(verify).GetByIdAsync(id));
    }

    [Fact]
    public async Task Update_DetachedEntity_IsMarkedModifiedAndSaved()
    {
        using var database = await CreateWithRequestsAsync();
        MaintenanceRequest detached;
        await using (var context = database.CreateContext())
        {
            detached = await context.MaintenanceRequests.AsNoTracking()
                .SingleAsync(r => r.Category == RequestCategory.Cleaning);
        }

        detached.ChangeStatus(RequestStatus.Cancelled);
        await using (var context = database.CreateContext())
        {
            new MaintenanceRequestRepository(context).Update(detached);
            await new UnitOfWork(context).SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        Assert.Equal(RequestStatus.Cancelled,
            (await verify.MaintenanceRequests.SingleAsync(r => r.Id == detached.Id)).Status);
    }
}