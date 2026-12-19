using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.Mappings;

/// <summary>Varlık → DTO dönüşümü (extension method). AutoMapper yerine elle yazılmış, okunması kolay kod.</summary>
public static class ApartmentMappings
{
    public static ApartmentDto ToDto(this Apartment apartment, int residentCount) => new(
        apartment.Id,
        apartment.ApartmentNumber,
        apartment.Floor,
        apartment.Status,
        apartment.Status.ToDisplayName(),
        residentCount,
        apartment.CreatedAt);
}
