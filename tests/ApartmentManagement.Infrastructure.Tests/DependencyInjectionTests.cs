using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Infrastructure.Persistence;
using ApartmentManagement.Infrastructure.Persistence.Context;
using ApartmentManagement.Infrastructure.Repositories;

using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace ApartmentManagement.Infrastructure.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddInfrastructure_RegistersAllServicesAsScoped()
    {
        using var provider = new ServiceCollection()
            .AddInfrastructure("Data Source=:memory:")
            .BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        using var scope = provider.CreateScope();
        var services = scope.ServiceProvider;

        Assert.IsType<ApartmentRepository>(services.GetRequiredService<IApartmentRepository>());
        Assert.IsType<ResidentRepository>(services.GetRequiredService<IResidentRepository>());
        Assert.IsType<BuildingManagerRepository>(services.GetRequiredService<IBuildingManagerRepository>());
        Assert.IsType<MaintenanceRequestRepository>(services.GetRequiredService<IMaintenanceRequestRepository>());
        Assert.IsType<UnitOfWork>(services.GetRequiredService<IUnitOfWork>());
        Assert.NotNull(services.GetRequiredService<DatabaseInitializer>());
        Assert.Same(services.GetRequiredService<AppDbContext>(), services.GetRequiredService<AppDbContext>());
    }

    [Fact]
    public async Task AddInfrastructure_WithFileDatabase_InitializesAndQueriesEndToEnd()
    {
        var path = Path.Combine(Path.GetTempPath(), $"am_test_{Guid.NewGuid():N}.db");
        try
        {
            await using (var provider = new ServiceCollection()
                .AddInfrastructure(DatabasePaths.BuildConnectionString(path))
                .BuildServiceProvider())
            {
                await using (var scope = provider.CreateAsyncScope())
                {
                    Assert.True(await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync());
                }

                await using (var scope = provider.CreateAsyncScope())
                {
                    var requests = scope.ServiceProvider.GetRequiredService<IMaintenanceRequestRepository>();
                    Assert.Equal(12, await requests.CountAsync());
                    Assert.False(await scope.ServiceProvider.GetRequiredService<DatabaseInitializer>().InitializeAsync());
                }
            }

            Assert.True(File.Exists(path));
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(path);
        }
    }

    [Fact]
    public void DatabasePaths_DefaultPath_IsInLocalApplicationDataFolder()
    {
        var path = DatabasePaths.GetDefaultDatabasePath();

        Assert.Equal(DatabasePaths.DatabaseFileName, Path.GetFileName(path));
        Assert.Equal(DatabasePaths.ApplicationFolderName, Path.GetFileName(Path.GetDirectoryName(path)));
        Assert.True(Directory.Exists(Path.GetDirectoryName(path)));
        Assert.DoesNotContain(Path.GetTempPath().TrimEnd(Path.DirectorySeparatorChar), path, StringComparison.Ordinal);
        Assert.Contains("Foreign Keys=True", DatabasePaths.GetDefaultConnectionString(), StringComparison.Ordinal);
    }
}