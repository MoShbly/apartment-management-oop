using ApartmentManagement.Infrastructure.Persistence;
using ApartmentManagement.Infrastructure.Tests.Support;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Tests.Persistence;

public class MigrationTests
{
    [Fact]
    public async Task Migrate_OnEmptyDatabase_AppliesInitialCreateAndCreatesTables()
    {
        using var database = SqliteTestDatabase.CreateEmpty();
        await using var context = database.CreateContext();

        await context.Database.MigrateAsync();

        var applied = await context.Database.GetAppliedMigrationsAsync();
        Assert.Contains(applied, m => m.EndsWith("_InitialCreate", StringComparison.Ordinal));
        Assert.Empty(await context.Database.GetPendingMigrationsAsync());

        foreach (var table in new[] { "Apartments", "People", "MaintenanceRequests" })
        {
            var count = database.Scalar($"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}'");
            Assert.Equal(1L, count);
        }
    }

    [Fact]
    public async Task Model_HasNoChangesMissingFromMigrations()
    {
        using var database = SqliteTestDatabase.CreateEmpty();
        await using var context = database.CreateContext();

        // Model ile son migration birebir aynı mı? (Yeni migration gerekmiyor olmalı.)
        Assert.False(context.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task MigratedDatabase_SupportsRepositoryCrud()
    {
        using var database = SqliteTestDatabase.CreateEmpty();
        await using (var context = database.CreateContext())
        {
            await context.Database.MigrateAsync();
            var apartment = await TestData.AddApartmentAsync(context, "Z-9", 3);
            await TestData.AddResidentAsync(context, apartment.Id);
        }

        await using var verify = database.CreateContext();
        Assert.Equal(1, await verify.Residents.CountAsync());
    }

    [Fact]
    public void ForeignKeys_AreEnabled_OnTestConnection()
    {
        using var database = SqliteTestDatabase.Create();

        Assert.Equal(1L, database.Scalar("PRAGMA foreign_keys;"));
    }

    [Fact]
    public void ForeignKeys_AreEnabled_WithDefaultConnectionStringBuilder()
    {
        var connectionString = DatabasePaths.BuildConnectionString(":memory:");
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys;";

        Assert.Equal(1L, command.ExecuteScalar());
    }

    [Fact]
    public async Task DatabaseInitializer_RunTwice_IsIdempotent()
    {
        using var database = SqliteTestDatabase.CreateEmpty();

        await using (var context = database.CreateContext())
        {
            Assert.True(await new DatabaseInitializer(context).InitializeAsync());
        }

        await using (var context = database.CreateContext())
        {
            Assert.False(await new DatabaseInitializer(context).InitializeAsync());
        }

        await using var verify = database.CreateContext();
        Assert.Equal(8, await verify.Apartments.CountAsync());
        Assert.Equal(12, await verify.MaintenanceRequests.CountAsync());
    }

    [Fact]
    public async Task DatabaseInitializer_WithoutSeed_CreatesEmptySchema()
    {
        using var database = SqliteTestDatabase.CreateEmpty();
        await using var context = database.CreateContext();

        var seeded = await new DatabaseInitializer(context).InitializeAsync(seedSampleData: false);

        Assert.False(seeded);
        Assert.Equal(0, await context.Apartments.CountAsync());
    }
}