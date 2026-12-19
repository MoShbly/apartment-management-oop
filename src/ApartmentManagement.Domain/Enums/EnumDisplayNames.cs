namespace ApartmentManagement.Domain.Enums;

/// <summary>
/// Enum değerlerinin kullanıcıya gösterilecek Türkçe karşılıkları (extension method).
/// Kod İngilizce kalır, arayüz ve mesajlar Türkçe gösterilir.
/// </summary>
public static class EnumDisplayNames
{
    public static string ToDisplayName(this RequestCategory category) => category switch
    {
        RequestCategory.Elevator => "Asansör",
        RequestCategory.Electrical => "Elektrik",
        RequestCategory.Plumbing => "Su Tesisatı",
        RequestCategory.Cleaning => "Temizlik",
        RequestCategory.Security => "Güvenlik",
        RequestCategory.Other => "Diğer",
        _ => category.ToString()
    };

    public static string ToDisplayName(this RequestPriority priority) => priority switch
    {
        RequestPriority.Low => "Düşük",
        RequestPriority.Medium => "Orta",
        RequestPriority.High => "Yüksek",
        _ => priority.ToString()
    };

    public static string ToDisplayName(this RequestStatus status) => status switch
    {
        RequestStatus.Pending => "Beklemede",
        RequestStatus.InProgress => "İşlemde",
        RequestStatus.Completed => "Tamamlandı",
        RequestStatus.Cancelled => "İptal Edildi",
        _ => status.ToString()
    };

    public static string ToDisplayName(this ApartmentStatus status) => status switch
    {
        ApartmentStatus.Vacant => "Boş",
        ApartmentStatus.Occupied => "Dolu",
        ApartmentStatus.UnderMaintenance => "Bakımda",
        _ => status.ToString()
    };
}
