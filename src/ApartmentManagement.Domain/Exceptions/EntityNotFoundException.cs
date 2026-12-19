namespace ApartmentManagement.Domain.Exceptions;

/// <summary>Aranan kayıt bulunamadı. <paramref name="entityName"/> Türkçe verilmelidir (örn. "Daire").</summary>
public sealed class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityName, int id)
        : base($"{entityName} bulunamadı (Id: {id}).")
    {
        EntityName = entityName;
        EntityId = id;
    }

    public string EntityName { get; }

    public int EntityId { get; }
}
