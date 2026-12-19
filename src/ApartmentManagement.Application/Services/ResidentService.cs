using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Application.Mappings;
using ApartmentManagement.Application.Validators;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;
using ApartmentManagement.Domain.Interfaces;
using ApartmentManagement.Domain.ValueObjects;

namespace ApartmentManagement.Application.Services;

/// <summary>
/// Sakin iş mantığı. Daire durumu senkronizasyonu: boş daireye sakin eklenince "Dolu",
/// dolu dairenin son sakini taşınınca/silinince "Boş" olur. "Bakımda" durumuna dokunulmaz.
/// </summary>
public sealed class ResidentService : IResidentService
{
    private const string EntityName = "Sakin";

    private readonly IResidentRepository _residents;
    private readonly IApartmentRepository _apartments;
    private readonly IUnitOfWork _unitOfWork;

    public ResidentService(IResidentRepository residents, IApartmentRepository apartments, IUnitOfWork unitOfWork)
    {
        _residents = residents;
        _apartments = apartments;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ResidentDto>> GetAllAsync(CancellationToken ct = default) =>
        ToSortedDtos(await _residents.GetAllAsync(ct));

    public async Task<ResidentDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var resident = await GetExistingAsync(id, ct);
        var apartment = resident.Apartment ?? await _apartments.GetByIdAsync(resident.ApartmentId, ct);
        return resident.ToDto(apartment?.ApartmentNumber);
    }

    public async Task<IReadOnlyList<ResidentDto>> SearchAsync(string? term, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await GetAllAsync(ct);
        }

        return ToSortedDtos(await _residents.SearchAsync(term.Trim(), ct));
    }

    public async Task<IReadOnlyList<ResidentDto>> GetByApartmentAsync(int apartmentId, CancellationToken ct = default) =>
        ToSortedDtos(await _residents.GetByApartmentAsync(apartmentId, ct));

    public async Task<ResidentDto> CreateAsync(CreateResidentDto dto, CancellationToken ct = default)
    {
        ResidentValidator.Validate(dto);
        var apartment = await GetApartmentAsync(dto.ApartmentId, ct);
        var phone = PhoneNumber.Create(dto.PhoneNumber);

        var resident = new Resident(dto.FirstName, dto.LastName, phone, apartment.Id, dto.Email);
        await _residents.AddAsync(resident, ct);
        MarkOccupiedIfVacant(apartment);

        await _unitOfWork.SaveChangesAsync(ct);
        return resident.ToDto(apartment.ApartmentNumber);
    }

    public async Task<ResidentDto> UpdateAsync(int id, UpdateResidentDto dto, CancellationToken ct = default)
    {
        ResidentValidator.Validate(dto);
        var resident = await GetExistingAsync(id, ct);
        var newApartment = await GetApartmentAsync(dto.ApartmentId, ct);
        var phone = PhoneNumber.Create(dto.PhoneNumber);
        var oldApartmentId = resident.ApartmentId;

        resident.Rename(dto.FirstName, dto.LastName);
        resident.UpdateContactInfo(phone, dto.Email);

        if (oldApartmentId != newApartment.Id)
        {
            // Taşınma: yeni daire dolar, eski daire boş kaldıysa "Boş" olur.
            // Not: eski talepler eski dairede kalır (talep oluşturulduğu andaki dairenin kaydıdır).
            resident.AssignToApartment(newApartment.Id);
            MarkOccupiedIfVacant(newApartment);
            await MarkVacantIfEmptyAsync(oldApartmentId, resident.Id, ct);
        }

        _residents.Update(resident);
        await _unitOfWork.SaveChangesAsync(ct);
        return resident.ToDto(newApartment.ApartmentNumber);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var resident = await GetExistingAsync(id, ct);

        if (await _residents.HasRequestsAsync(id, ct))
        {
            throw new BusinessRuleException(
                "Bu sakine ait talepler olduğu için silinemez. Önce sakinin taleplerini silin.");
        }

        _residents.Remove(resident);
        await MarkVacantIfEmptyAsync(resident.ApartmentId, resident.Id, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private void MarkOccupiedIfVacant(Apartment apartment)
    {
        if (apartment.Status == ApartmentStatus.Vacant)
        {
            apartment.ChangeStatus(ApartmentStatus.Occupied);
            _apartments.Update(apartment);
        }
    }

    /// <summary>Dairede (ayrılan sakin dışında) kimse kalmadıysa ve daire "Dolu" ise "Boş" yapar.</summary>
    private async Task MarkVacantIfEmptyAsync(int apartmentId, int leavingResidentId, CancellationToken ct)
    {
        var apartment = await _apartments.GetByIdAsync(apartmentId, ct);
        if (apartment is null || apartment.Status != ApartmentStatus.Occupied)
        {
            return;
        }

        var residents = await _residents.GetByApartmentAsync(apartmentId, ct);
        if (!residents.Any(r => r.Id != leavingResidentId))
        {
            apartment.ChangeStatus(ApartmentStatus.Vacant);
            _apartments.Update(apartment);
        }
    }

    private async Task<Resident> GetExistingAsync(int id, CancellationToken ct) =>
        await _residents.GetByIdAsync(id, ct) ?? throw new EntityNotFoundException(EntityName, id);

    private async Task<Apartment> GetApartmentAsync(int apartmentId, CancellationToken ct) =>
        await _apartments.GetByIdAsync(apartmentId, ct) ?? throw new EntityNotFoundException("Daire", apartmentId);

    private static List<ResidentDto> ToSortedDtos(IEnumerable<Resident> residents) => residents
        .OrderBy(r => r.LastName, StringComparer.CurrentCulture)
        .ThenBy(r => r.FirstName, StringComparer.CurrentCulture)
        .Select(r => r.ToDto())
        .ToList();
}
