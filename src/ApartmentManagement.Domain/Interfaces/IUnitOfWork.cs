namespace ApartmentManagement.Domain.Interfaces;

/// <summary>Unit of Work: depolarda yapılan değişiklikleri tek işlemde veritabanına kaydeder.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
