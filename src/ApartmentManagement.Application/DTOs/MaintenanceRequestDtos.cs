using ApartmentManagement.Domain.Enums;

namespace ApartmentManagement.Application.DTOs;

/// <summary>
/// Arayüzde gösterilen talep bilgisi. Enum değerleri ve Türkçe karşılıkları (…Display) birlikte verilir;
/// böylece arayüz Domain yardımcılarını bilmek zorunda kalmaz.
/// </summary>
public sealed record MaintenanceRequestDto(
    int Id,
    string Title,
    string Description,
    RequestCategory Category,
    string CategoryDisplay,
    RequestPriority Priority,
    string PriorityDisplay,
    RequestStatus Status,
    string StatusDisplay,
    int ResidentId,
    string ResidentFullName,
    int ApartmentId,
    string ApartmentNumber,
    RequestCategory? AiSuggestedCategory,
    string? AiSuggestedCategoryDisplay,
    float? AiConfidence,
    bool IsAiSuggestionOverridden,
    bool IsOpen,
    IReadOnlyList<RequestStatus> AllowedNextStatuses,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>
/// Yeni talep isteği. ApartmentId istenmez: serviste sakinin dairesinden türetilir.
/// AI önerisi kullanıldıysa önerilen kategori ve güven değeri de gönderilir (öneri değiştirildi mi görülebilsin diye).
/// </summary>
public sealed record CreateMaintenanceRequestDto(
    string Title,
    string Description,
    RequestCategory Category,
    RequestPriority Priority,
    int ResidentId,
    RequestCategory? AiSuggestedCategory = null,
    float? AiConfidence = null);

/// <summary>Talep güncelleme isteği (durum ayrı olarak ChangeStatusAsync ile değiştirilir).</summary>
public sealed record UpdateMaintenanceRequestDto(
    string Title,
    string Description,
    RequestCategory Category,
    RequestPriority Priority);

/// <summary>Talep filtresi; null alanlar filtre olarak uygulanmaz.</summary>
public sealed record RequestFilterDto(
    RequestCategory? Category = null,
    RequestPriority? Priority = null,
    RequestStatus? Status = null,
    string? SearchText = null);
