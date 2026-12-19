using ApartmentManagement.Domain.Common;
using ApartmentManagement.Domain.ValueObjects;

namespace ApartmentManagement.Domain.Entities;

/// <summary>Kalıtım: <see cref="Person"/> sınıfından türeyen daire sakini. Her sakin bir daireye bağlıdır.</summary>
public class Resident : Person
{
    /// <summary>EF Core için parametresiz yapıcı.</summary>
    private Resident()
    {
    }

    public Resident(string firstName, string lastName, PhoneNumber phoneNumber, int apartmentId, string? email = null)
        : base(firstName, lastName, phoneNumber, email)
    {
        AssignToApartment(apartmentId);
    }

    public int ApartmentId { get; private set; }

    /// <summary>Navigasyon özelliği (EF Core doldurur).</summary>
    public Apartment? Apartment { get; private set; }

    /// <summary>Sakini başka bir daireye taşır; Id pozitif olmalıdır.</summary>
    public void AssignToApartment(int apartmentId)
    {
        ApartmentId = Guard.ValidId(apartmentId, nameof(ApartmentId), "daire");
    }

    /// <summary>Polimorfizm: soyut metodun sakin için gerçeklemesi.</summary>
    public override string GetRoleDescription() => "Daire Sakini";
}
