using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Infrastructure.Persistence;
using ApartmentManagement.Infrastructure.Persistence.Context;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Repositories;

/// <summary>
/// Unit of Work: depolarda yapılan tüm değişiklikleri tek bir SaveChanges ile (tek işlemde) kaydeder.
/// Veritabanı hataları kullanıcıya gösterilebilecek Türkçe bir <see cref="DatabaseOperationException"/>'a çevrilir.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    // SQLite genişletilmiş hata kodları: https://www.sqlite.org/rescode.html
    private const int SqliteConstraintUnique = 2067;
    private const int SqliteConstraintPrimaryKey = 1555;
    private const int SqliteConstraintForeignKey = 787;

    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            DiscardPendingChanges();
            throw new DatabaseOperationException(Classify(ex), ex);
        }
        catch (InvalidOperationException ex) when (IsSeveredRequiredRelationship(ex))
        {
            // İlişkili kayıtlar (örn. dairenin sakinleri) aynı bağlamda yüklüyse, Restrict ilişkisi
            // EF Core tarafından veritabanına gitmeden engellenir. Kullanıcıya aynı Türkçe mesaj gösterilir.
            DiscardPendingChanges();
            throw new DatabaseOperationException(DatabaseErrorKind.ForeignKeyConstraint, ex);
        }
    }

    /// <summary>
    /// Kaydedilemeyen değişiklikleri geri alır. Aksi halde başarısız bir silme/ekleme bağlamda bekler ve
    /// sonraki (ilgisiz) her SaveChanges çağrısı da aynı hatayla başarısız olurdu.
    /// </summary>
    private void DiscardPendingChanges()
    {
        var pending = _context.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        foreach (var entry in pending)
        {
            if (entry.State == EntityState.Added)
            {
                entry.State = EntityState.Detached;
            }
            else
            {
                entry.CurrentValues.SetValues(entry.OriginalValues);
                entry.State = EntityState.Unchanged;
            }
        }
    }

    /// <summary>EF Core'un "zorunlu ilişki koparıldı" hatası mı? (Restrict ilişkide, ilişkili kayıt bellekteyken silme.)</summary>
    /// <remarks>
    /// Dikkat: EF Core bu durum için ayrı bir istisna türü sunmadığından İngilizce mesaj metni kontrol edilir.
    /// EF Core sürümü yükseltilirse mesaj değişebilir; UnitOfWork testleri bu durumu yakalar.
    /// </remarks>
    private static bool IsSeveredRequiredRelationship(InvalidOperationException exception) =>
        exception.Message.Contains("has been severed", StringComparison.Ordinal);

    private static DatabaseErrorKind Classify(DbUpdateException exception)
    {
        if (exception.InnerException is not SqliteException sqliteException)
        {
            return DatabaseErrorKind.Other;
        }

        // Not: SQLite yabancı anahtar hatalarında genişletilmiş kod (787) her zaman dolmaz;
        // bu yüzden SQLite'ın sabit (İngilizce) hata metni de kontrol edilir.
        var code = sqliteException.SqliteExtendedErrorCode;
        var message = sqliteException.Message;

        if (code is SqliteConstraintUnique or SqliteConstraintPrimaryKey
            || message.Contains("UNIQUE constraint failed", StringComparison.Ordinal))
        {
            return DatabaseErrorKind.UniqueConstraint;
        }

        if (code == SqliteConstraintForeignKey
            || message.Contains("FOREIGN KEY constraint failed", StringComparison.Ordinal))
        {
            return DatabaseErrorKind.ForeignKeyConstraint;
        }

        return DatabaseErrorKind.Other;
    }
}