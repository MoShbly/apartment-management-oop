using ApartmentManagement.Domain.Common;
using ApartmentManagement.Domain.ValueObjects;

namespace ApartmentManagement.Domain.Entities;

/// <summary>
/// Kalıtım: <see cref="Person"/> sınıfından türeyen bina yöneticisi (binanın iletişim sorumlusu).
/// Sakinlerle birlikte tek bir List&lt;Person&gt; rehberinde polimorfik olarak gösterilir.
/// </summary>
public class BuildingManager : Person
{
    /// <summary>EF Core için parametresiz yapıcı.</summary>
    private BuildingManager()
    {
        Title = string.Empty;
    }

    public BuildingManager(
        string firstName,
        string lastName,
        PhoneNumber phoneNumber,
        string title,
        string? email = null,
        string? companyName = null)
        : base(firstName, lastName, phoneNumber, email)
    {
        Title = string.Empty;
        UpdateManagementInfo(title, companyName);
    }

    /// <summary>Görev unvanı, örn. "Site Yöneticisi".</summary>
    public string Title { get; private set; }

    /// <summary>Profesyonel yönetim şirketi (varsa).</summary>
    public string? CompanyName { get; private set; }

    public void UpdateManagementInfo(string title, string? companyName)
    {
        var validTitle = Guard.RequiredText(title, nameof(Title), "Unvan", 2, 100);
        var validCompany = Guard.OptionalText(companyName, nameof(CompanyName), "Şirket adı", 150);
        Title = validTitle;
        CompanyName = validCompany;
    }

    /// <summary>Polimorfizm: soyut metodun yönetici için gerçeklemesi.</summary>
    public override string GetRoleDescription() => "Bina Yöneticisi";
}
