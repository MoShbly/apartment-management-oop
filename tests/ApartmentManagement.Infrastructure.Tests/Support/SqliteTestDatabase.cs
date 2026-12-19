using ApartmentManagement.Infrastructure.Persistence.Context;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Tests.Support;

/// <summary>
/// Gerçek SQLite (bellek içi) veritabanı. Bağlantı test boyunca açık tutulur; kapatılınca veritabanı silinir.
/// Böylece yabancı anahtar ve benzersizlik kısıtları gerçekten uygulanır (EF InMemory sağlayıcısının aksine).
/// </summary>
public sealed class SqliteTestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    private SqliteTestDatabase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
    }

    public SqliteConnection Connection => _connection;

    /// <summary>Şema EnsureCreated ile oluşturulur (hızlı).</summary>
    public static SqliteTestDatabase Create()
    {
        var database = new SqliteTestDatabase();
        using var context = database.CreateContext();
        context.Database.EnsureCreated();
        return database;
    }

    /// <summary>Şema oluşturulmaz (migration testleri için).</summary>
    public static SqliteTestDatabase CreateEmpty() => new();

    /// <summary>Her çağrıda yeni bir bağlam (izleme önbelleği boş) döner; bağlantı paylaşılır.</summary>
    public AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        return new AppDbContext(options);
    }

    /// <summary>Ham SQL ile tek değer okur (veritabanında gerçekte ne saklandığını doğrulamak için).</summary>
    public object? Scalar(string sql)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    public void Dispose() => _connection.Dispose();
}