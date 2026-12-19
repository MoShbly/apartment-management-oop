using ApartmentManagement.Domain.Common;
using ApartmentManagement.Domain.ValueObjects;

namespace ApartmentManagement.Domain.Entities;

/// <summary>
/// Soyutlama + Kalıtım: sakin ve yöneticinin ortak özelliklerini taşıyan soyut sınıf.
/// Polimorfizm: her alt sınıf <see cref="GetRoleDescription"/> metodunu kendine göre ezer (override).
/// </summary>
public abstract class Person : BaseEntity
{
    /// <summary>EF Core için parametresiz yapıcı.</summary>
    protected Person()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        PhoneNumber = null!;
    }

    protected Person(string firstName, string lastName, PhoneNumber phoneNumber, string? email)
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        PhoneNumber = null!;
        Rename(firstName, lastName);
        UpdateContactInfo(phoneNumber, email);
    }

    public string FirstName { get; protected set; }

    public string LastName { get; protected set; }

    public PhoneNumber PhoneNumber { get; protected set; }

    public string? Email { get; protected set; }

    public string FullName => $"{FirstName} {LastName}";

    /// <summary>Polimorfizm: kişinin sistemdeki rolü ("Daire Sakini", "Bina Yöneticisi").</summary>
    public abstract string GetRoleDescription();

    /// <summary>Kapsülleme: ad/soyad yalnızca doğrulanarak değiştirilebilir.</summary>
    public void Rename(string firstName, string lastName)
    {
        // Önce tüm değerler doğrulanır, sonra atanır: hata olursa nesne yarım güncellenmez.
        var validFirstName = Guard.RequiredText(firstName, nameof(FirstName), "Ad", 2, 50);
        var validLastName = Guard.RequiredText(lastName, nameof(LastName), "Soyad", 2, 50);
        FirstName = validFirstName;
        LastName = validLastName;
    }

    /// <summary>İletişim bilgisini günceller; e-posta isteğe bağlıdır (boş → null).</summary>
    public void UpdateContactInfo(PhoneNumber phoneNumber, string? email)
    {
        var validPhone = Guard.NotNull(phoneNumber, nameof(PhoneNumber), "Telefon numarası");
        var validEmail = Guard.OptionalEmail(email, nameof(Email));
        PhoneNumber = validPhone;
        Email = validEmail;
    }

    /// <summary>Polimorfizm: object.ToString() ezilir, rol bilgisi alt sınıftan gelir.</summary>
    public override string ToString() => $"{FullName} ({GetRoleDescription()})";
}
