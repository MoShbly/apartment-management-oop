using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Infrastructure.Persistence;

/// <summary>Veritabanı hatasının türü (kullanıcıya uygun mesajı seçmek için).</summary>
public enum DatabaseErrorKind
{
    /// <summary>Benzersizlik ihlali (örn. aynı daire numarası).</summary>
    UniqueConstraint,

    /// <summary>Yabancı anahtar ihlali (örn. sakini olan daireyi silmek).</summary>
    ForeignKeyConstraint,

    /// <summary>Diğer kayıt hataları.</summary>
    Other
}

/// <summary>
/// Kalıtım: <see cref="DomainException"/> türevi olduğu için arayüz bu hatayı da diğer iş kuralı hataları gibi
/// yakalar ve Türkçe mesajı gösterir. Teknik ayrıntı (SQL hatası) yalnızca <see cref="Exception.InnerException"/>
/// içinde saklanır, kullanıcıya gösterilmez.
/// </summary>
public sealed class DatabaseOperationException : DomainException
{
    public const string DefaultMessage = "Veritabanı kaydı sırasında bir hata oluştu: ilişkili kayıtlar olabilir.";
    public const string UniqueMessage = "Aynı bilgilere sahip bir kayıt zaten mevcut (örn. aynı daire numarası).";
    public const string ForeignKeyMessage =
        "İlişkili kayıtlar bulunduğu için işlem tamamlanamadı (örn. sakini veya talebi olan bir kayıt silinemez).";

    public DatabaseOperationException(DatabaseErrorKind kind, Exception innerException)
        : base(GetMessage(kind), innerException)
    {
        Kind = kind;
    }

    public DatabaseErrorKind Kind { get; }

    private static string GetMessage(DatabaseErrorKind kind) => kind switch
    {
        DatabaseErrorKind.UniqueConstraint => UniqueMessage,
        DatabaseErrorKind.ForeignKeyConstraint => ForeignKeyMessage,
        _ => DefaultMessage
    };
}