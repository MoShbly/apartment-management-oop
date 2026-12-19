using ApartmentManagement.Domain.Entities;

namespace ApartmentManagement.Domain.Interfaces;

/// <summary>
/// Soyutlama: genel (generic) depo arayüzü. Uygulama katmanı yalnızca bu sözleşmeyi bilir;
/// EF Core gerçeklemesi Infrastructure katmanındadır. Değişiklikler <see cref="IUnitOfWork"/> ile kaydedilir.
/// </summary>
/// <typeparam name="T"><see cref="BaseEntity"/> türevi varlık.</typeparam>
public interface IRepository<T>
    where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);

    Task AddAsync(T entity, CancellationToken ct = default);

    void Update(T entity);

    void Remove(T entity);

    Task<int> CountAsync(CancellationToken ct = default);
}
