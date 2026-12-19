namespace ApartmentManagement.Domain.Exceptions;

/// <summary>Geçersiz alan değeri (boş ad, hatalı telefon vb.). <see cref="FieldName"/> hatalı alanı belirtir.</summary>
public sealed class DomainValidationException : DomainException
{
    public DomainValidationException(string fieldName, string message)
        : base(message)
    {
        FieldName = fieldName;
    }

    /// <summary>Hatalı alanın (property) adı, örn. "ApartmentNumber".</summary>
    public string FieldName { get; }
}
