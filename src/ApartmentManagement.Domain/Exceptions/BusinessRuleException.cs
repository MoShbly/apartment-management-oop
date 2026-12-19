namespace ApartmentManagement.Domain.Exceptions;

/// <summary>Genel iş kuralı ihlali (örn. "Sakini bulunan bir daire silinemez.").</summary>
public sealed class BusinessRuleException : DomainException
{
    public BusinessRuleException(string message)
        : base(message)
    {
    }
}
