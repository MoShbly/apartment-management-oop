using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Entities;

namespace ApartmentManagement.Application.Mappings;

public static class PersonMappings
{
    /// <summary>
    /// Polimorfizm: parametre türü soyut <see cref="Person"/>'dır; GetRoleDescription() çalışma anında
    /// nesnenin gerçek türüne (Resident / BuildingManager) göre ilgili override'ı çağırır.
    /// </summary>
    public static PersonDto ToPersonDto(this Person person) => new(
        person.Id,
        person.FullName,
        person.GetRoleDescription(),
        person.PhoneNumber.FormatForDisplay(),
        person.Email,
        (person as Resident)?.Apartment?.ApartmentNumber);
}
