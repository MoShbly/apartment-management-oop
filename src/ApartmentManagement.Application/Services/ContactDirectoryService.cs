using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Application.Mappings;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Interfaces;

namespace ApartmentManagement.Application.Services;

/// <summary>
/// Polimorfizm gösterimi: farklı türdeki nesneler (BuildingManager, Resident) ortak ata tür olan
/// <see cref="Person"/> listesinde birlikte tutulur. Döngüde aynı GetRoleDescription() çağrısı
/// her nesne için kendi sınıfındaki override'ı çalıştırır.
/// </summary>
public sealed class ContactDirectoryService : IContactDirectoryService
{
    private readonly IResidentRepository _residents;
    private readonly IBuildingManagerRepository _managers;

    public ContactDirectoryService(IResidentRepository residents, IBuildingManagerRepository managers)
    {
        _residents = residents;
        _managers = managers;
    }

    public async Task<IReadOnlyList<PersonDto>> GetAllContactsAsync(CancellationToken ct = default)
    {
        var managers = await _managers.GetAllAsync(ct);
        var residents = await _residents.GetAllAsync(ct);

        // Yöneticiler önce, sonra sakinler; her grup kendi içinde ada göre sıralı.
        List<Person> people = [];
        people.AddRange(managers.OrderBy(m => m.FullName, StringComparer.CurrentCulture));
        people.AddRange(residents.OrderBy(r => r.FullName, StringComparer.CurrentCulture));

        return people.Select(person => person.ToPersonDto()).ToList();
    }

    public async Task<IReadOnlyList<PersonDto>> SearchAsync(string? term, CancellationToken ct = default)
    {
        var contacts = await GetAllContactsAsync(ct);
        if (string.IsNullOrWhiteSpace(term))
        {
            return contacts;
        }

        var text = term.Trim();
        return contacts.Where(c => Matches(c, text)).ToList();
    }

    private static bool Matches(PersonDto contact, string text) =>
        Contains(contact.FullName, text)
        || Contains(contact.Phone.Replace(" ", string.Empty, StringComparison.Ordinal), text.Replace(" ", string.Empty, StringComparison.Ordinal))
        || Contains(contact.Email, text)
        || Contains(contact.ApartmentNumber, text);

    private static bool Contains(string? source, string text) =>
        source is not null && source.Contains(text, StringComparison.CurrentCultureIgnoreCase);
}
