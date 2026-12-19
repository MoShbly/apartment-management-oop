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
/// Talep iş mantığı. Yapay zekâ yalnızca <see cref="IRequestClassificationService"/> arayüzü üzerinden
/// kullanılır; ML.NET'in kendisi bu katmanda bilinmez (soyutlama + gevşek bağlılık).
/// </summary>
public sealed class MaintenanceRequestService : IMaintenanceRequestService
{
    private const string EntityName = "Talep";

    private readonly IMaintenanceRequestRepository _requests;
    private readonly IResidentRepository _residents;
    private readonly IApartmentRepository _apartments;
    private readonly IRequestClassificationService _classifier;
    private readonly IUnitOfWork _unitOfWork;

    public MaintenanceRequestService(
        IMaintenanceRequestRepository requests,
        IResidentRepository residents,
        IApartmentRepository apartments,
        IRequestClassificationService classifier,
        IUnitOfWork unitOfWork)
    {
        _requests = requests;
        _residents = residents;
        _apartments = apartments;
        _classifier = classifier;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<MaintenanceRequestDto>> GetAllAsync(CancellationToken ct = default) =>
        ToSortedDtos(await _requests.GetAllAsync(ct));

    public async Task<MaintenanceRequestDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        await ToDtoAsync(await GetExistingAsync(id, ct), ct);

    public Task<IReadOnlyList<MaintenanceRequestDto>> SearchAsync(string? term, CancellationToken ct = default) =>
        FilterAsync(new RequestFilterDto(SearchText: term), ct);

    public async Task<IReadOnlyList<MaintenanceRequestDto>> FilterAsync(
        RequestFilterDto filter,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var searchText = string.IsNullOrWhiteSpace(filter.SearchText) ? null : filter.SearchText.Trim();
        var requests = await _requests.FilterAsync(filter.Category, filter.Priority, filter.Status, searchText, ct);
        return ToSortedDtos(requests);
    }

    public async Task<MaintenanceRequestDto> CreateAsync(CreateMaintenanceRequestDto dto, CancellationToken ct = default)
    {
        MaintenanceRequestValidator.Validate(dto);
        var resident = await _residents.GetByIdAsync(dto.ResidentId, ct)
            ?? throw new EntityNotFoundException("Sakin", dto.ResidentId);

        // Daire bilgisi formdan alınmaz, sakinin o anki dairesinden türetilir (tutarlılık).
        var request = new MaintenanceRequest(
            dto.Title,
            dto.Description,
            dto.Category,
            dto.Priority,
            resident.Id,
            resident.ApartmentId,
            dto.AiSuggestedCategory,
            dto.AiConfidence);

        await _requests.AddAsync(request, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        var apartment = resident.Apartment ?? await _apartments.GetByIdAsync(resident.ApartmentId, ct);
        return request.ToDto(resident, apartment);
    }

    public async Task<MaintenanceRequestDto> UpdateAsync(
        int id,
        UpdateMaintenanceRequestDto dto,
        CancellationToken ct = default)
    {
        MaintenanceRequestValidator.Validate(dto);
        var request = await GetExistingAsync(id, ct);

        if (!request.IsOpen)
        {
            throw new BusinessRuleException("Kapanmış (tamamlanan veya iptal edilen) bir talep düzenlenemez.");
        }

        request.UpdateDetails(dto.Title, dto.Description, dto.Category, dto.Priority);
        _requests.Update(request);
        await _unitOfWork.SaveChangesAsync(ct);
        return await ToDtoAsync(request, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var request = await GetExistingAsync(id, ct);
        _requests.Remove(request);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<MaintenanceRequestDto> ChangeStatusAsync(
        int id,
        RequestStatus newStatus,
        CancellationToken ct = default)
    {
        var request = await GetExistingAsync(id, ct);

        // Geçiş kuralları Domain'dedir; kurala aykırıysa InvalidStatusTransitionException fırlar.
        request.ChangeStatus(newStatus);
        _requests.Update(request);
        await _unitOfWork.SaveChangesAsync(ct);
        return await ToDtoAsync(request, ct);
    }

    public async Task<ClassificationResult> SuggestClassificationAsync(
        string description,
        CancellationToken ct = default)
    {
        var text = MaintenanceRequestValidator.ValidateDescriptionForSuggestion(description);
        return await _classifier.ClassifyAsync(text, ct);
    }

    private async Task<MaintenanceRequest> GetExistingAsync(int id, CancellationToken ct) =>
        await _requests.GetByIdAsync(id, ct) ?? throw new EntityNotFoundException(EntityName, id);

    /// <summary>Tek kayıt için: navigasyonlar yüklenmemişse sakin ve daire ayrıca okunur.</summary>
    private async Task<MaintenanceRequestDto> ToDtoAsync(MaintenanceRequest request, CancellationToken ct)
    {
        var resident = request.Resident ?? await _residents.GetByIdAsync(request.ResidentId, ct);
        var apartment = request.Apartment ?? await _apartments.GetByIdAsync(request.ApartmentId, ct);
        return request.ToDto(resident, apartment);
    }

    /// <summary>En yeni talep en üstte.</summary>
    private static List<MaintenanceRequestDto> ToSortedDtos(IEnumerable<MaintenanceRequest> requests) => requests
        .OrderByDescending(r => r.CreatedAt)
        .ThenByDescending(r => r.Id)
        .Select(r => r.ToDto())
        .ToList();
}
