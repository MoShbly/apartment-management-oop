using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Application.Tests.Fakes;
using ApartmentManagement.Domain.Interfaces;

using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.Application.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddApplication_RegistersAllServicesAsScoped_AndTheyResolve()
    {
        var db = new FakeDatabase();
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton<IApartmentRepository>(new FakeApartmentRepository(db));
        services.AddSingleton<IResidentRepository>(new FakeResidentRepository(db));
        services.AddSingleton<IBuildingManagerRepository>(new FakeBuildingManagerRepository(db));
        services.AddSingleton<IMaintenanceRequestRepository>(new FakeMaintenanceRequestRepository(db));
        services.AddSingleton<IUnitOfWork>(new FakeUnitOfWork());
        services.AddSingleton<IRequestClassificationService>(new FakeClassificationService());

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        using var scope = provider.CreateScope();

        Type[] serviceTypes =
        [
            typeof(IApartmentService), typeof(IResidentService), typeof(IMaintenanceRequestService),
            typeof(IDashboardService), typeof(IReportService), typeof(IContactDirectoryService)
        ];

        foreach (var type in serviceTypes)
        {
            Assert.NotNull(scope.ServiceProvider.GetRequiredService(type));
            Assert.Equal(ServiceLifetime.Scoped, services.Single(d => d.ServiceType == type).Lifetime);
        }
    }
}
