namespace ApartmentManagement.Domain.Entities;

/// <summary>
/// Soyutlama + Kalıtım: tüm varlıkların ortak atası (abstract, doğrudan örneklenemez).
/// Kapsülleme: Id ve CreatedAt yalnızca sınıf hiyerarşisi içinden (protected set) atanabilir.
/// </summary>
public abstract class BaseEntity
{
    protected BaseEntity()
    {
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>Birincil anahtar; veritabanı tarafından üretilir.</summary>
    public int Id { get; protected set; }

    /// <summary>Oluşturulma zamanı (UTC).</summary>
    public DateTime CreatedAt { get; protected set; }
}
