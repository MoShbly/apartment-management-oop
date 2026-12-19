namespace ApartmentManagement.Infrastructure.Persistence.Configurations;

/// <summary>Eşleme sınıflarında ortak kullanılan sütun uzunlukları (Domain sınırlarıyla uyumlu).</summary>
internal static class ConfigurationConstants
{
    /// <summary>Enum değerleri metin olarak saklanır ("Pending", "Elevator" ...).</summary>
    public const int EnumMaxLength = 20;

    /// <summary>Normalleştirilmiş telefon numarası 11 hanedir.</summary>
    public const int PhoneMaxLength = 11;

    public const int PersonNameMaxLength = 50;

    public const int EmailMaxLength = 100;
}