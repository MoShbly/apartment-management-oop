using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Application.Interfaces;
using ApartmentManagement.Application.Mappings;
using ApartmentManagement.Application.Validators;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;
using ApartmentManagement.Domain.Interfaces;

namespace ApartmentManagement.Application.Services;

/// <summary>
/// Daire iş mantığı. Bağımlılıklar (depolar, UnitOfWork) yapıcıdan enjekte edilir (Dependency Injection):
/// servis yalnızca arayüzleri bilir, EF Core'u bilmez.
/// </summary>
public sealed class ApartmentService : IApartmentService
{
    private const string EntityName = "Daire";

    private readonly IApartmentRepository _apartments;
    private readonly IResidentRepository _residents;
    private readonly IUnitOfWork _unitOfWork;

    public ApartmentService(IApartmentRepository apartments, IResidentRepository residents, IUnitOfWork unitOfWork)
    {
        _apartments = apartments;
        _residents = residents;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ApartmentDto>> GetAllAsync(CancellationToken ct = default)
    {
        var apartments = await _apartments.GetAllAsync(ct);
        return await MapWithResidentCountsAsync(apartments, ct);
    }

    public async Task<ApartmentDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var apartment = await GetExistingAsync(id, ct);
        return apartment.ToDto(await CountResidentsAsync(id, ct));
    }

    public async Task<IReadOnlyList<ApartmentDto>> SearchAsync(string? term, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            return await GetAllAsync(ct);
        }

        var apartments = await _apartments.SearchByNumberAsync(term.Trim(), ct);
        return await MapWithResidentCountsAsync(apartments, ct);
    }

    public async Task<ApartmentDto> CreateAsync(CreateApartmentDto dto, CancellationToken ct = default)
    {
        ApartmentValidator.Validate(dto);
        await EnsureNumberIsUniqueAsync(dto.ApartmentNumber, excludeId: null, ct);
        EnsureStatusMatchesResidents(dto.Status, residentCount: 0);

        var apartment = new Apartment(dto.ApartmentNumber, dto.Floor, dto.Status);
        await _apartments.AddAsync(apartment, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return apartment.ToDto(residentCount: 0);
    }

    public async Task<ApartmentDto> UpdateAsync(int id, UpdateApartmentDto dto, CancellationToken ct = default)
    {
        ApartmentValidator.Validate(dto);
        var apartment = await GetExistingAsync(id, ct);
        await EnsureNumberIsUniqueAsync(dto.ApartmentNumber, excludeId: id, ct);
        var residentCount = await CountResidentsAsync(id, ct);
        EnsureStatusMatchesResidents(dto.Status, residentCount);

        apartment.UpdateDetails(dto.ApartmentNumber, dto.Floor);
        apartment.ChangeStatus(dto.Status);
        _apartments.Update(apartment);
        await _unitOfWork.SaveChangesAsync(ct);
        return apartment.ToDto(residentCount);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var apartment = await GetExistingAsync(id, ct);

        if (await _apartments.HasResidentsAsync(id, ct))
        {
            throw new BusinessRuleException(
                "Bu daireye kayıtlı sakinler olduğu için silinemez. Önce sakinleri başka daireye taşıyın veya silin.");
        }

        if (await _apartments.HasRequestsAsync(id, ct))
        {
            throw new BusinessRuleException("Bu daireye ait talepler olduğu için silinemez.");
        }

        _apartments.Remove(apartment);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ApartmentDto> ChangeStatusAsync(int id, ApartmentStatus status, CancellationToken ct = default)
    {
        var apartment = await GetExistingAsync(id, ct);
        var residentCount = await CountResidentsAsync(id, ct);
        EnsureStatusMatchesResidents(status, residentCount);

        apartment.ChangeStatus(status);
        _apartments.Update(apartment);
        await _unitOfWork.SaveChangesAsync(ct);
        return apartment.ToDto(residentCount);
    }

    /// <summary>
    /// Elle durum değişikliği kuralı: sakini olan daire "Boş", sakini olmayan daire "Dolu" yapılamaz.
    /// "Bakımda" her zaman elle seçilebilir ve otomatik olarak değiştirilmez.
    /// </summary>
    private static void EnsureStatusMatchesResidents(ApartmentStatus status, int residentCount)
    {
        if (!Enum.IsDefined(status))
        {
            throw new DomainValidationException("Status", "Geçersiz daire durumu değeri.");
        }

        if (status == ApartmentStatus.Vacant && residentCount > 0)
        {
            throw new BusinessRuleException("Sakini bulunan bir daire 'Boş' durumuna getirilemez.");
        }

        if (status == ApartmentStatus.Occupied && residentCount == 0)
        {
            throw new BusinessRuleException(
                "Sakini olmayan bir daire 'Dolu' durumuna getirilemez. Sakin eklendiğinde durum otomatik olarak 'Dolu' olur.");
        }
    }

    private async Task EnsureNumberIsUniqueAsync(string apartmentNumber, int? excludeId, CancellationToken ct)
    {
        var normalized = ApartmentValidator.NormalizeNumber(apartmentNumber);
        if (await _apartments.ExistsByNumberAsync(normalized, excludeId, ct))
        {
            throw new DuplicateEntityException(EntityName, normalized);
        }
    }

    private async Task<Apartment> GetExistingAsync(int id, CancellationToken ct) =>
        await _apartments.GetByIdAsync(id, ct) ?? throw new EntityNotFoundException(EntityName, id);

    private async Task<int> CountResidentsAsync(int apartmentId, CancellationToken ct) =>
        (await _residents.GetByApartmentAsync(apartmentId, ct)).Count;

    /// <summary>
    /// LINQ: sakinler ApartmentId'ye göre gruplanır (GroupBy) ve Dictionary'ye çevrilir;
    /// böylece her daire için ayrı sorgu atmadan sakin sayısı bulunur.
    /// </summary>
    private async Task<IReadOnlyList<ApartmentDto>> MapWithResidentCountsAsync(
        IEnumerable<Apartment> apartments,
        CancellationToken ct)
    {
        var residents = await _residents.GetAllAsync(ct);
        Dictionary<int, int> countsByApartment = residents
            .GroupBy(r => r.ApartmentId)
            .ToDictionary(g => g.Key, g => g.Count());

        return apartments
            .OrderBy(a => a.Floor)
            .ThenBy(a => a.ApartmentNumber, StringComparer.Ordinal)
            .Select(a => a.ToDto(countsByApartment.GetValueOrDefault(a.Id)))
            .ToList();
    }
}
