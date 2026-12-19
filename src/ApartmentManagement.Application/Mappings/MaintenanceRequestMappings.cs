using ApartmentManagement.Application.DTOs;
using ApartmentManagement.Domain.Entities;
using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.Mappings;

public static class MaintenanceRequestMappings
{
    /// <summary>
    /// Sakin adı ve daire numarası navigasyon özelliklerinden alınır; yüklenmemişlerse
    /// isteğe bağlı <paramref name="resident"/> / <paramref name="apartment"/> parametreleri kullanılır.
    /// </summary>
    public static MaintenanceRequestDto ToDto(
        this MaintenanceRequest request,
        Resident? resident = null,
        Apartment? apartment = null) => new(
        request.Id,
        request.Title,
        request.Description,
        request.Category,
        request.Category.ToDisplayName(),
        request.Priority,
        request.Priority.ToDisplayName(),
        request.Status,
        request.Status.ToDisplayName(),
        request.ResidentId,
        (request.Resident ?? resident)?.FullName ?? string.Empty,
        request.ApartmentId,
        (request.Apartment ?? apartment)?.ApartmentNumber ?? string.Empty,
        request.AiSuggestedCategory,
        request.AiSuggestedCategory?.ToDisplayName(),
        request.AiConfidence,
        request.IsAiSuggestionOverridden,
        request.IsOpen,
        MaintenanceRequest.GetAllowedTransitions(request.Status),
        request.CreatedAt,
        request.UpdatedAt);
}
