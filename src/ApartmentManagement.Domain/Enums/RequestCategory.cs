namespace ApartmentManagement.Domain.Enums;

/// <summary>Arıza/talep kategorisi. Değer isimleri sabittir; diğer katmanlar (AI veri seti, veritabanı) bunlara bağlıdır.</summary>
public enum RequestCategory
{
    Elevator = 0,
    Electrical = 1,
    Plumbing = 2,
    Cleaning = 3,
    Security = 4,
    Other = 5
}
