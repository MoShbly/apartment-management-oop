namespace ApartmentManagement.Domain.Exceptions;

/// <summary>
/// Soyutlama + Polimorfizm: tüm iş kuralı hatalarının ortak (abstract) temel sınıfı.
/// Arayüz yalnızca <c>catch (DomainException ex)</c> yazarak tüm alt türleri yakalar;
/// <see cref="Exception.Message"/> Türkçedir ve kullanıcıya güvenle gösterilebilir.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message)
        : base(message)
    {
    }

    protected DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
