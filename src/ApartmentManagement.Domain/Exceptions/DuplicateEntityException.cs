namespace ApartmentManagement.Domain.Exceptions;

/// <summary>Aynı anahtarla ikinci kayıt eklenmeye çalışıldı (örn. aynı daire numarası).</summary>
public sealed class DuplicateEntityException : DomainException
{
    public DuplicateEntityException(string entityName, string key)
        : base($"{entityName} zaten kayıtlı: {key}.")
    {
        EntityName = entityName;
        Key = key;
    }

    public string EntityName { get; }

    public string Key { get; }
}
