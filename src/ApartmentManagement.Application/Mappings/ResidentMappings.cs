using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Entities;

namespace ApartmentManagement.Application.Mappings;

public static class ResidentMappings
{
    /// <summary>
    /// <paramref name="apartmentNumber"/> verilmezse navigasyon özelliğindeki (Apartment) numara kullanılır.
    /// </summary>
    public static ResidentDto ToDto(this Resident resident, string? apartmentNumber = null) => new(
        resident.Id,
        resident.FirstName,
        resident.LastName,
        resident.FullName,
        resident.PhoneNumber.FormatForDisplay(),
        resident.Email,
        resident.ApartmentId,
        apartmentNumber ?? resident.Apartment?.ApartmentNumber ?? string.Empty,
        resident.CreatedAt);
}
