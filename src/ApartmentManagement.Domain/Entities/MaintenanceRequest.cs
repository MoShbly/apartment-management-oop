using ApartmentManagement.Domain.Common;
using ApartmentManagement.Domain.Enums;
using ApartmentManagement.Domain.Exceptions;

namespace ApartmentManagement.Domain.Entities;

/// <summary>
/// Arıza/talep varlığı. Kapsülleme: durum yalnızca <see cref="ChangeStatus"/> ile ve
/// izin verilen geçişlere göre değişebilir; her değişiklik <see cref="UpdatedAt"/> alanını günceller.
/// </summary>
public class MaintenanceRequest : BaseEntity
{
    /// <summary>
    /// Durum geçiş kuralları tek yerde (Dictionary): anahtar mevcut durum, değer gidilebilecek durumlar.
    /// Completed ve Cancelled son durumlardır; hiçbir yere geçilemez.
    /// </summary>
    private static readonly Dictionary<RequestStatus, RequestStatus[]> AllowedTransitions = new()
    {
        [RequestStatus.Pending] = [RequestStatus.InProgress, RequestStatus.Cancelled],
        [RequestStatus.InProgress] = [RequestStatus.Completed, RequestStatus.Cancelled, RequestStatus.Pending],
        [RequestStatus.Completed] = [],
        [RequestStatus.Cancelled] = []
    };

    /// <summary>EF Core için parametresiz yapıcı.</summary>
    private MaintenanceRequest()
    {
        Title = string.Empty;
        Description = string.Empty;
    }

    public MaintenanceRequest(
        string title,
        string description,
        RequestCategory category,
        RequestPriority priority,
        int residentId,
        int apartmentId,
        RequestCategory? aiSuggestedCategory = null,
        float? aiConfidence = null)
    {
        Title = string.Empty;
        Description = string.Empty;
        SetDetails(title, description, category, priority);
        ResidentId = Guard.ValidId(residentId, nameof(ResidentId), "sakin");
        ApartmentId = Guard.ValidId(apartmentId, nameof(ApartmentId), "daire");
        SetAiSuggestion(aiSuggestedCategory, aiConfidence);
        Status = RequestStatus.Pending;
    }

    public string Title { get; private set; }

    public string Description { get; private set; }

    public RequestCategory Category { get; private set; }

    public RequestPriority Priority { get; private set; }

    /// <summary>Yeni talepler her zaman <see cref="RequestStatus.Pending"/> ile başlar.</summary>
    public RequestStatus Status { get; private set; }

    public int ResidentId { get; private set; }

    public int ApartmentId { get; private set; }

    /// <summary>Son değişiklik zamanı (UTC); hiç değişmediyse null.</summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>Yapay zekânın önerdiği kategori (varsa).</summary>
    public RequestCategory? AiSuggestedCategory { get; private set; }

    /// <summary>Yapay zekâ önerisinin güven değeri (0..1).</summary>
    public float? AiConfidence { get; private set; }

    public Resident? Resident { get; private set; }

    public Apartment? Apartment { get; private set; }

    /// <summary>Kullanıcı AI önerisini kabul etmeyip farklı bir kategori seçtiyse true.</summary>
    public bool IsAiSuggestionOverridden => AiSuggestedCategory.HasValue && AiSuggestedCategory != Category;

    /// <summary>Talep hâlâ açık mı (Beklemede veya İşlemde)?</summary>
    public bool IsOpen => Status is RequestStatus.Pending or RequestStatus.InProgress;

    /// <summary>Belirli bir durumdan gidilebilecek durumlar (arayüzde seçenekleri listelemek için).</summary>
    public static IReadOnlyList<RequestStatus> GetAllowedTransitions(RequestStatus from) =>
        AllowedTransitions.TryGetValue(from, out var targets) ? targets : [];

    public bool CanChangeStatusTo(RequestStatus newStatus) =>
        GetAllowedTransitions(Status).Contains(newStatus);

    public void UpdateDetails(string title, string description, RequestCategory category, RequestPriority priority)
    {
        SetDetails(title, description, category, priority);
        Touch();
    }

    /// <summary>
    /// Durumu değiştirir. Aynı duruma geçiş "no-op" kabul edilir: hata fırlatılmaz, UpdatedAt değişmez
    /// (formda durum değiştirilmeden Kaydet'e basılması normal bir kullanımdır).
    /// </summary>
    /// <exception cref="InvalidStatusTransitionException">Geçiş kurallara aykırıysa.</exception>
    public void ChangeStatus(RequestStatus newStatus)
    {
        Guard.DefinedEnum(newStatus, nameof(Status), "talep durumu");

        if (newStatus == Status)
        {
            return;
        }

        if (!CanChangeStatusTo(newStatus))
        {
            throw new InvalidStatusTransitionException(Status, newStatus);
        }

        Status = newStatus;
        Touch();
    }

    /// <summary>AI önerisini kaydeder (talep oluşturulduktan sonra sınıflandırma yapılırsa).</summary>
    public void RecordAiSuggestion(RequestCategory suggestedCategory, float confidence)
    {
        SetAiSuggestion(suggestedCategory, confidence);
        Touch();
    }

    public override string ToString() => $"#{Id} {Title} [{Status.ToDisplayName()}]";

    private void SetDetails(string title, string description, RequestCategory category, RequestPriority priority)
    {
        // Önce tüm alanlar doğrulanır, sonra atanır: hata olursa nesne yarım güncellenmez.
        var validTitle = Guard.RequiredText(title, nameof(Title), "Talep başlığı", 3, 100);
        var validDescription = Guard.RequiredText(description, nameof(Description), "Talep açıklaması", 5, 1000);
        var validCategory = Guard.DefinedEnum(category, nameof(Category), "kategori");
        var validPriority = Guard.DefinedEnum(priority, nameof(Priority), "öncelik");
        Title = validTitle;
        Description = validDescription;
        Category = validCategory;
        Priority = validPriority;
    }

    private void SetAiSuggestion(RequestCategory? suggestedCategory, float? confidence)
    {
        if (suggestedCategory.HasValue)
        {
            Guard.DefinedEnum(suggestedCategory.Value, nameof(AiSuggestedCategory), "AI kategori");
        }

        if (confidence.HasValue)
        {
            if (!suggestedCategory.HasValue)
            {
                throw new DomainValidationException(
                    nameof(AiConfidence),
                    "AI güven değeri yalnızca bir AI kategori önerisiyle birlikte girilebilir.");
            }

            if (float.IsNaN(confidence.Value) || confidence.Value < 0f || confidence.Value > 1f)
            {
                throw new DomainValidationException(nameof(AiConfidence), "AI güven değeri 0 ile 1 arasında olmalıdır.");
            }
        }

        AiSuggestedCategory = suggestedCategory;
        AiConfidence = confidence;
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}
