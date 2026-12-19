using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Infrastructure.Persistence.Context;

using Microsoft.EntityFrameworkCore;

namespace ApartmentManagement.Infrastructure.Repositories;

/// <summary>
/// Soyutlama + Kalıtım + Generic: tüm depoların ortak EF Core gerçeklemesi.
/// Alt sınıflar <see cref="Query"/> (Include) ve <see cref="ApplyDefaultOrder"/> (sıralama) metotlarını
/// ezerek (override) kendi davranışlarını belirler. Kayıt işlemi burada yapılmaz; <see cref="UnitOfWork"/> yapar.
/// </summary>
/// <remarks>
/// Okunan varlıklar izlenir (tracking): servis katmanı bir kaydı okuyup değiştirdikten sonra
/// yalnızca SaveChanges çağırarak güncelleyebilir. Veri hacmi küçük olduğundan AsNoTracking kullanılmamıştır.
/// </remarks>
public abstract class Repository<T> : IRepository<T>
    where T : BaseEntity
{
    protected Repository(AppDbContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    protected AppDbContext Context { get; }

    protected DbSet<T> Set => Context.Set<T>();

    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await Query().FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default)
    {
        return await ApplyDefaultOrder(Query()).ToListAsync(ct);
    }

    public virtual async Task AddAsync(T entity, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await Set.AddAsync(entity, ct);
    }

    /// <summary>
    /// Bu bağlamdan okunan varlıklar zaten izlendiği için ek bir işlem gerekmez.
    /// Yalnızca izlenmeyen (başka yerden gelen) bir nesne verilirse "Modified" olarak işaretlenir.
    /// </summary>
    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (Context.Entry(entity).State == EntityState.Detached)
        {
            Set.Update(entity);
        }
    }

    public virtual void Remove(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Set.Remove(entity);
    }

    public virtual Task<int> CountAsync(CancellationToken ct = default)
    {
        return Set.CountAsync(ct);
    }

    /// <summary>Temel sorgu; alt sınıflar navigasyonları eklemek için ezer (Include).</summary>
    protected virtual IQueryable<T> Query() => Set;

    /// <summary>Listelerin her zaman aynı sırada gelmesi için varsayılan sıralama.</summary>
    protected virtual IQueryable<T> ApplyDefaultOrder(IQueryable<T> query) => query.OrderBy(e => e.Id);
}